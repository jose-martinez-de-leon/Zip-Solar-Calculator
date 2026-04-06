using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms.VisualStyles;

namespace Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }
        //Component initializations 

        String zipEntered = String.Empty;
        Label label2 = new Label();
        Label Zip = new Label();
        Button Back = new Button();
        Label wattage = new Label();
        Label efficiency = new Label();
        Label panels = new Label();
        Label label3 = new Label();
        TextBox wattage2 = new TextBox();
        TextBox efficiency2 = new TextBox();
        TextBox panels2 = new TextBox();
        Chart energyProduced = new Chart();
        Button Calculate = new Button();
        Label Result = new Label();
        Label Savings = new Label();
        Button CalculateSavings = new Button();
        TextBox Cost = new TextBox();
        TextBox personalRate = new TextBox();
        Label newCost = new Label();
        int[] kWh = {0,0,0,0,0,0,0,0,0,0,0,0,0,0};
        int[] monthlySavings = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] energyPerSqFt = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };


        string[] months = {
    "January", "February", "March", "April", "May", "June",
    "July", "August", "September", "October", "November", "December"
        };
        string[] states = {
    "Alabama", "Alaska", "Arizona", "Arkansas", "California", "Colorado", "Connecticut", "Delaware", "District Of Columbia", "Florida", "Georgia", "Hawaii", "Idaho", "Illinois", "Indiana", "Iowa", "Kansas",
    "Kentucky", "Louisiana", "Maine", "Maryland", "Massachusetts", "Michigan", "Minnesota", "Mississippi", "Missouri", "Montana", "Nebraska", "Nevada", "New Hampshire", "New Jersey", "New Mexico", "New York", "North Caroliona",
    "North Dakota", "Ohio", "Oklahoma", "Oregon", "Pennsylvania", "Rhode Island", "South Carolina", "South Dakota", "Tennessee", "Texas", "Utah", "Vermont", "Virginia", "Washington", "West Virginia", "Wisconsin", "Wyoming"
        };
        //Cost of 1 kWh of energy per state cents
        double[] stateRates = {
    16.00, 26.88, 15.28, 13.33, 33.52, 16.16, 27.24, 18.15, 22.70, 15.36, 16.00, 40.96, 12.07, 18.33, 16.60, 15.39, 15.00, 13.62, 12.64, 28.14, 19.33, 30.37, 20.85, 17.14, 13.94, 15.84, 14.85, 13.17, 11.42, 23.51, 24.88, 14.77, 26.53,
    13.33, 13.68, 17.52, 13.62, 15.77, 19.70, 26.84, 14.71, 14.23, 13.98, 15.23, 13.12, 23.21, 15.41, 12.98, 15.82, 18.57, 14.89
        };
        int[] days = new int[] { 31, 28, 31, 30, 31, 30, 31, 30, 31, 30, 31, 30, 365 };


        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                button1_Click(sender, e);
            }
        }
        private bool isAProperZip(String zip)
        {
            if(textBox1.Text.Length == 4)
            {
                textBox1.Text = "0" + textBox1.Text;
            }
            for (char i = 'A'; i <= 'Z'; i++)
            {
                if (!(textBox1.Text.IndexOf(i.ToString().ToLower()) == -1 && textBox1.Text.Length == 5 && textBox1.Text.IndexOf(i.ToString()) == -1))
                {
                    MessageBox.Show("Please enter a proper ZIP code format");
                    return false;
                }
            }
            return true;
        }

        private bool zipExisits(String zip)
        {
            string[] Zips = File.ReadAllLines(@"C:\Users\hhs-compsci\Desktop\Zips.txt");
            bool isProperZip = isAProperZip(textBox1.Text);
            foreach (string line in Zips)
            {
                if (line.IndexOf(textBox1.Text) > -1 && isProperZip)
                {
                    return true;
                }
            }
            MessageBox.Show("Please enter an existing ZIP code");
            return false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string[] Zips = File.ReadAllLines(@"C:\Users\hhs-compsci\Desktop\Zips.txt");
            bool properZip = isAProperZip(textBox1.Text);
            if(!properZip) { return; }
            bool exisitingZip = zipExisits(textBox1.Text);
            if (!exisitingZip) { return; }
            foreach (string line in Zips)
            {
                if (line.IndexOf(textBox1.Text) > -1 && properZip)
                {
                    MessageBox.Show("Your city is: " + line);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sunHoursLine = string.Empty;
            bool properZip = isAProperZip(textBox1.Text);
            if(!properZip) { return; }
            bool exisitingZip = zipExisits(textBox1.Text);
            if (!exisitingZip) { return; }
            string[] lines = File.ReadAllLines(@"C:\Users\hhs-compsci\Desktop\zips-sunhours-result.csv");
            foreach (string line in lines)
            {
                string line2 = line; ;
                if (line.IndexOf(",") == 4)
                {
                    line2 = "0" + line;
                }
                if (line2.IndexOf(textBox1.Text) > -1)
                {
                    sunHoursLine = line2;
                }
            }
            if (properZip && zipExisits(textBox1.Text))
            {
                chart1.Series.Clear();

                button2.Visible = false;
                chart1.ChartAreas[0].AxisX.Interval = 1;
                string seriesName = "Average Peak Sun Hours Per Month";
                Series series = new Series(seriesName);
                Series avg = new Series("Average Sun Hours Per Year");
                avg.ChartType = SeriesChartType.Line;
                avg.Color = Color.Black;
                avg.BorderWidth = 2;
                avg.BorderDashStyle = ChartDashStyle.Dash; // Optional: dashed line
                series.ChartType = SeriesChartType.Column;

                series.Color = Color.Blue;

                series.BorderWidth = 2;

                chart1.Series.Add(series);
                chart1.Series.Add(avg);
                string[] sunHoursValues = sunHoursLine.Split(',');

                series.Points.AddXY("January", double.Parse(sunHoursValues[1]));
                series.Points.AddXY("February", double.Parse(sunHoursValues[2]));
                series.Points.AddXY("March", double.Parse(sunHoursValues[3]));
                series.Points.AddXY("April", double.Parse(sunHoursValues[4]));
                series.Points.AddXY("May", double.Parse(sunHoursValues[5]));
                series.Points.AddXY("June", double.Parse(sunHoursValues[6]));
                series.Points.AddXY("July", double.Parse(sunHoursValues[7]));
                series.Points.AddXY("August", double.Parse(sunHoursValues[8]));
                series.Points.AddXY("September", double.Parse(sunHoursValues[9]));
                series.Points.AddXY("October", double.Parse(sunHoursValues[10]));
                series.Points.AddXY("November", double.Parse(sunHoursValues[11]));
                series.Points.AddXY("December", double.Parse(sunHoursValues[12]));

                double avgValue = double.Parse(sunHoursValues[13]);

                // Create a horizontal line across all months
                

                foreach (string month in months)
                {
                    avg.Points.AddXY(month, avgValue);
                }

                chart1.Visible = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (isAProperZip(textBox1.Text) && zipExisits(textBox1.Text))
            {
                chart1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                label1.Visible = false;
                button1.Visible = false;
                CalculateSavings.Visible = false;

                this.Controls.Add(label3);
                label3.Text = "Please enter your current";
                label3.AutoSize = true;
                label3.Location = new Point(330, 81);
                label3.Visible = true;

                label2.AutoSize = true;
                this.Controls.Add(label2);
                label2.Text = "home size in square feet";
                label2.Location = new Point(300, 95);
                label2.Visible = true;

                this.Controls.Add(Zip);
                Zip.AutoSize = true;
                Zip.Location = new Point(490, 60);
                Zip.Visible = true;
                Zip.Text = "Entered zip: " + textBox1.Text;
                
                textBox1.Text = String.Empty;

                this.Controls.Add(Back);
                Back.Visible = true;
                Back.Text = "Back";
                Back.Size = new Size(112, 23);
                Back.Location = new Point(484, 12);

                this.Controls.Add(wattage);
                wattage.Text = "Solar Panel Wattage: ";
                wattage.Location = new Point(310, 130);
                wattage.AutoSize = true;
                wattage.Visible = true;

                this.Controls.Add(efficiency);
                efficiency.Text = "Solar Panel Efficiency Coefficient (0-1): ";
                efficiency.Location = new Point(240, 160);
                efficiency.AutoSize = true;
                efficiency.Visible = true;

                this.Controls.Add(panels);
                panels.Text = "Number of Solar Panels: ";
                panels.Location = new Point(300, 190);
                panels.AutoSize = true;
                panels.Visible = true;

                this.Controls.Add(wattage2);
                wattage2.Location = new Point(484, 130);
                wattage2.Width = 120;
                wattage2.Visible = true;

                this.Controls.Add(panels2);
                panels2.Location = new Point(484, 160);
                panels2.Width = 120;
                panels2.Visible = true;

                this.Controls.Add(efficiency2);
                efficiency2.Location = new Point(484, 190);
                efficiency2.Width = 120;
                efficiency2.Visible = true;

                this.Controls.Add(Calculate);
                Calculate.Location = new Point(484, 220);
                Calculate.AutoSize = true;
                Calculate.Visible = true;
                Calculate.Text = ("Show Graph");

                this.Controls.Add(energyProduced);
                energyProduced.Location = new Point(20, 270);
                energyProduced.Size = new Size(1054, 300);
                

                this.Controls.Add(CalculateSavings);
                CalculateSavings.Location = new Point(484, 600);
                CalculateSavings.AutoSize = true;
                CalculateSavings.BringToFront();
                CalculateSavings.Text = ("Calculate My Savings");

                this.Controls.Add(Result);
                Result.Location = new Point(484, 280);
                Result.AutoSize = true;

                this.Controls.Add(Savings);
                Savings.Location = new Point(484, 75);
                Savings.AutoSize = true;

                this.Controls.Add(newCost);
                newCost.Location = new Point(484, 350);
                newCost.AutoSize = true;

                this.Controls.Add(Cost);
                Cost.Location = new Point(484, 350);
                Cost.Width = 120;

                this.Controls.Add(personalRate);
                personalRate.Location = new Point(484, 370);
                personalRate.Width = 120;
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            button2.Visible = true;
            button3.Visible = true;
            label1.Visible = true;
            textBox1.Visible = true;
            label2.Visible = false;
            label3.Visible = false;
            button1.Visible = false;
            Back.Visible = false;
            zipEntered = Zip.Text.Substring(13);
            Zip.Visible = false;
            efficiency.Visible = false;
            efficiency2.Visible = false;
            wattage.Visible = false;
            wattage2.Visible = false;
            panels.Visible = false;
            panels2.Visible = false;
            Result.Visible = false;
            Savings.Visible = false;
            Calculate.Visible = false;
            CalculateSavings.Visible = false;
            Cost.Visible = false;
            personalRate.Visible = false;
            energyProduced.Visible = false;
            textBox1.Text = zipEntered;
            button1.Visible = true;
            newCost.Visible = false;
        }

        private bool isANum(string str)
        {
            return double.TryParse(str.Replace(",", ""), out _);
        }


        private void Calculate_Click(object sender, EventArgs e)
        {
            try
            {
                Result.Visible = true;

                CalculateSavings.Visible = true;
                double watts = 400;
                if (isANum(wattage2.Text)) { watts = double.Parse(wattage2.Text); }

                double efficient = 0.22;
                if (isANum(efficiency2.Text)) { efficient = double.Parse(efficiency2.Text); }

                double solarpanels = 1;
                if (isANum(panels2.Text)) { solarpanels = double.Parse(panels2.Text); }

                string sunHoursLine = string.Empty;

                string[] lines = File.ReadAllLines(@"C:\Users\hhs-compsci\Desktop\zips-sunhours-result.csv");

                foreach (string line in lines)
                {
                    string line2 = line; 
                    if (line.IndexOf(",") == 4)
                    {
                        line2 = "0" + line;
                    }
                    if (line2.IndexOf(Zip.Text.Substring(13)) > -1)
                    {
                        sunHoursLine = line2;
                    }
                }
                if (sunHoursLine.Length == 0) { MessageBox.Show("error"); }

                string[] sunHoursValues = sunHoursLine.Split(',');
                int[] energyPerMonth = new int[12];

                Result.Text = "Approximate Output";
                for (int i = 0; i < months.Length; i++)
                {
                    Result.Text += (Environment.NewLine);
                    Result.Text += (months[i] + ": " + (int)((watts * efficient * solarpanels * double.Parse(sunHoursValues[i + 1]) * days[i]) / 1000.0) + " kWh");
                    energyPerMonth[i] = (int)((watts * efficient * solarpanels * double.Parse(sunHoursValues[i + 1]) * days[i]) / 1000.0);
                    kWh[i] = (int)((watts * efficient * solarpanels * double.Parse(sunHoursValues[i + 1]) * days[i]) / 1000.0);
                }
                Result.Text += (Environment.NewLine);
                Result.Text += ("Annually: " + (int)((watts * efficient * solarpanels * double.Parse(sunHoursValues[13]) * days[12]) / 1000.0) + " kWh");
                kWh[12] = (int)((watts * efficient * solarpanels * double.Parse(sunHoursValues[13]) * days[12]) / 1000.0);

                showEnergyChart(energyPerMonth);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + "\n\n" + ex.StackTrace);
            }
        }

        private void CalculateSavings_Click(object sender, EventArgs e)
        {
            Cost.Visible = true;
            label3.Visible = false;
            personalRate.Visible = true;
            Savings.Visible = true;
            label2.Visible = false;
            zipEntered = Zip.Text.Substring(13);
            efficiency.Visible = false;
            efficiency2.Visible = false;
            wattage.Visible = false;
            wattage2.Visible = false;
            panels.Visible = false;
            panels2.Visible = false;
            Result.Visible = false;
            Savings.Visible = true;
            Calculate.Visible = false;
            CalculateSavings.Visible = false;
            Cost.Visible = false;
            personalRate.Visible = false;
            energyProduced.Visible = false;
            button1.Visible = false;
            textBox1.Visible = false;
            newCost.Visible = true;
   
            string[] Zips = File.ReadAllLines(@"C:\Users\hhs-compsci\Desktop\Zips.txt");
            string enteredZip = Zip.Text.Substring(13).Trim();
            string state = string.Empty;
            string foundLine = string.Empty;

            for (int i = 0; i < Zips.Length; i++)
            {
                if (Zips[i].Contains(enteredZip))
                {
                    foundLine = Zips[i];
                    break;
                }
            }

            int stateIndex = -1;
            for (int i = 0; i < states.Length; i++)
            {
                if (foundLine.IndexOf(states[i], StringComparison.OrdinalIgnoreCase) > -1)
                {
                    state = states[i];
                    stateIndex = i;
                    break;
                }
            }

            double StateRate = stateRates[stateIndex];

            Savings.Text = "Approximate Savings";
            Savings.Text += (Environment.NewLine);

            for(int i = 0; i < months.Length; i++)
            {
                Savings.Text += months[i] + ": $" + ((int)(kWh[i] * StateRate) / 100);
                monthlySavings[i] = ((int)(kWh[i] * StateRate) / 100);
                Savings.Text += (Environment.NewLine);
            }
            Savings.Text += "Annually: $" + ((int)(kWh[12] * StateRate)/100);
            monthlySavings[12] = ((int)(kWh[12] * StateRate) / 100);

            double homeSize = 2225;
            if (isANum(textBox1.Text)) { homeSize = double.Parse(textBox1.Text); }

            for (int i = 0; i < months.Length; i++)
            {
                energyPerSqFt[i] = (int)(0.7 * homeSize + 255.0);
            }
            energyPerSqFt[12] = ((int)(0.7 * homeSize + 255.0)) * 12;

            newCost.Text = "Estimated New Energy Bill Costs";
            newCost.Text += (Environment.NewLine);

            for (int i = 0; i < months.Length; i++)
            {
                newCost.Text += months[i] + ": $" + (((int)(energyPerSqFt[i] * StateRate) / 100) - monthlySavings[i]);
                newCost.Text += (Environment.NewLine);
            }
            newCost.Text += "Annually: $" + (((int)(energyPerSqFt[12] * StateRate) / 100) - monthlySavings[12]);
        }

        private void showEnergyChart(int[] energyPerMonth)
        {
            Legend legend = new Legend("Legend");
            energyProduced.Legends.Clear();
            energyProduced.Legends.Add(legend);
            energyProduced.Series.Clear();
            energyProduced.ChartAreas.Clear();
            ChartArea chartArea = new ChartArea("MainArea");
            energyProduced.ChartAreas.Add(chartArea);
            chart1.Visible = false;
            int i = 0;

            string seriesName = "Energy Produced per month";
            Series series = new Series(seriesName);
            energyProduced.Series.Add(series);
            series.IsVisibleInLegend = true;
            series.ChartArea = "MainArea";
            chartArea.BackColor = Color.LightBlue;
            energyProduced.BackColor = Color.White;

            series.ChartType = SeriesChartType.Column;

            series.Color = Color.Blue;

            series.BorderWidth = 2;
            energyProduced.ChartAreas[0].AxisX.Interval = 1;

            foreach (String month in months)
            {
                series.Points.AddXY(month, energyPerMonth[i]);
                i++;
            }
            energyProduced.BringToFront();
            energyProduced.Visible = true;
        }
    }
}
