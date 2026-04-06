package com.scraper;

import org.json.JSONObject;

import java.io.*;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.*;

public class PeakSunHoursScraper {

    private static final String INPUT_FILE = "uszips.csv";
    private static final String OUTPUT_FILE = "solar-data.csv";

    private static final String API_KEY = "YOUR_API_KEY_HERE";
    private static final String API_URL = "https://developer.nrel.gov/api/solar/solar_resource/v1.json";

    private static final int BASE_DELAY_MS = 300;

    public static void main(String[] args) {
        List<ZipCode> zipCodes = loadZipCodes(INPUT_FILE);
        Set<String> completed = loadCompletedZips();

        try (BufferedWriter writer = new BufferedWriter(new FileWriter(OUTPUT_FILE, true))) {

            if (Files.notExists(Paths.get(OUTPUT_FILE)) || Files.size(Paths.get(OUTPUT_FILE)) == 0) {
                writer.write("ZipCode,Jan,Feb,Mar,Apr,May,Jun,Jul,Aug,Sep,Oct,Nov,Dec,Annual");
                writer.newLine();
            }

            int count = 0;
            int total = zipCodes.size();

            for (ZipCode zip : zipCodes) {

                if (completed.contains(zip.zip)) {
                    System.out.println("Skipping: " + zip.zip);
                    continue;
                }

                boolean success = false;
                int retryDelay = 60_000;

                while (!success) {
                    try {
                        count++;
                        System.out.println("Processing (" + count + "/" + total + "): " + zip.zip);

                        double[] values = fetchSolarData(zip);

                        if (values != null) {
                            writer.write(zip.zip);
                            for (double v : values) {
                                writer.write("," + String.format("%.2f", v));
                            }
                            writer.newLine();
                            writer.flush();
                        } else {
                            writer.write(zip.zip + ",ERROR");
                            writer.newLine();
                        }

                        success = true;

                        Thread.sleep(BASE_DELAY_MS);

                    } catch (TooManyRequestsException e) {
                        System.out.println("⚠️ Rate limited. Waiting " + (retryDelay / 1000) + " seconds...");
                        Thread.sleep(retryDelay);

                        retryDelay = Math.min(retryDelay * 2, 300_000);

                    } catch (Exception e) {
                        System.err.println("Error with ZIP " + zip.zip + ": " + e.getMessage());
                        success = true;
                    }
                }
            }

        } catch (Exception e) {
            e.printStackTrace();
        }

        System.out.println("✅ Scraping complete.");
    }

    private static double[] fetchSolarData(ZipCode zip) throws Exception {
        String urlStr = String.format("%s?api_key=%s&lat=%f&lon=%f",
                API_URL, API_KEY, zip.lat, zip.lon);

        HttpURLConnection conn = (HttpURLConnection) new URL(urlStr).openConnection();
        conn.setRequestMethod("GET");

        int status = conn.getResponseCode();

        if (status == 429) {
            throw new TooManyRequestsException();
        }

        if (status != 200) {
            throw new RuntimeException("HTTP error: " + status);
        }

        BufferedReader reader = new BufferedReader(
                new InputStreamReader(conn.getInputStream())
        );

        StringBuilder jsonStr = new StringBuilder();
        String line;

        while ((line = reader.readLine()) != null) {
            jsonStr.append(line);
        }

        reader.close();

        JSONObject json = new JSONObject(jsonStr.toString());
        JSONObject outputs = json.getJSONObject("outputs");

        Object avgDniObj = outputs.get("avg_dni");

        // Handle "no data"
        if (avgDniObj instanceof String &&
                "no data".equalsIgnoreCase((String) avgDniObj)) {
            return null;
        }

        JSONObject avgDni = (JSONObject) avgDniObj;

        double annual = avgDni.optDouble("annual", -1);

        JSONObject monthly = avgDni.optJSONObject("monthly");

        if (monthly == null) {
            return null;
        }

        String[] months = {
                "jan","feb","mar","apr","may","jun",
                "jul","aug","sep","oct","nov","dec"
        };

        double[] values = new double[13];

        for (int i = 0; i < 12; i++) {
            values[i] = monthly.optDouble(months[i], -1);
        }

        values[12] = annual;

        return values;
    }

    private static List<ZipCode> loadZipCodes(String file) {
        List<ZipCode> list = new ArrayList<>();

        try (BufferedReader br = new BufferedReader(new FileReader(file))) {
            String line;

            br.readLine(); // skip header

            while ((line = br.readLine()) != null) {
                String[] parts = line.split(",");

                String zip = parts[0];
                double lat = Double.parseDouble(parts[1]);
                double lon = Double.parseDouble(parts[2]);

                list.add(new ZipCode(zip, lat, lon));
            }

        } catch (Exception e) {
            e.printStackTrace();
        }

        return list;
    }

    private static Set<String> loadCompletedZips() {
        Set<String> set = new HashSet<>();

        File file = new File(OUTPUT_FILE);
        if (!file.exists()) return set;

        try (BufferedReader br = new BufferedReader(new FileReader(file))) {

            br.readLine();

            String line;
            while ((line = br.readLine()) != null) {
                String zip = line.split(",")[0];
                set.add(zip);
            }

        } catch (Exception ignored) {}

        return set;
    }
    static class ZipCode {
        String zip;
        double lat;
        double lon;

        ZipCode(String zip, double lat, double lon) {
            this.zip = zip;
            this.lat = lat;
            this.lon = lon;
        }
    }
    static class TooManyRequestsException extends Exception {}
}