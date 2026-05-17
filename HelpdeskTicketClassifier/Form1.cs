namespace HelpdeskTicketClassifier
{
    public partial class Form1 : Form
    {//This block stores the current ticket information so other buttons can use it later
        string currentTicketId = "";
        string currentCreatedTime = "";
        string currentCategory = "";
        string currentPriority = "";
        string currentConfidence = "";
        string currentTeam = "";
        string currentSummary = "";
        string currentResponse = "";

        bool currentTicketSaved = false;//The current ticket has not been saved yet.
        private string CsvEscape(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        public Form1()
        {
            InitializeComponent();

                TicketHistory.Columns.Add("TicketId", "Ticket ID");
                TicketHistory.Columns.Add("CreatedTime", "Created Time");
                TicketHistory.Columns.Add("Category", "Category");
                TicketHistory.Columns.Add("Priority", "Priority");
                TicketHistory.Columns.Add("Confidence", "Confidence");
                TicketHistory.Columns.Add("Team", "Team");
                
                TicketHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                TicketHistory.ReadOnly = true;
                TicketHistory.AllowUserToAddRows = false;
                TicketHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LoadTicketsFromCsv();
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnClassify_Click(object sender, EventArgs e)
        {
            string issue = txtIssue.Text.ToLower();
            if (string.IsNullOrWhiteSpace(issue))
            {
                txtResult.Text = "Please enter a user issue first.";
                return;
            }

            string category = "";
            string priority = "";
            string team = "";
            string summary = "";
            string response = "";
            string confidence = "";

            if (issue.Contains("phishing") || issue.Contains("suspicious") || issue.Contains("scam") || issue.Contains("virus") || issue.Contains("malware"))
            {
                category = "Security / Phishing Issue";
                priority = "High";
                team = "Security Team";
                summary = "User reported a possible security threat such as phishing, malware, or a suspicious message.";
                response = "Please do not click any links or download attachments. Report the message to the security team and change your password if you shared any information.";
                confidence = "95%";
            }
            else if (issue.Contains("payroll") || issue.Contains("hr") || issue.Contains("timesheet") || issue.Contains("workday") || issue.Contains("benefits"))
            {
                category = "Payroll / HR System Issue";
                priority = "Medium";
                team = "HR Systems Support";
                summary = "User is experiencing an issue related to payroll, timesheets, benefits, or an HR system.";
                response = "Please confirm the employee ID, affected pay period or timesheet date, and any error message shown. HR Systems Support can review the account or payroll system settings.";
                confidence = "90%";
            }
            else if (issue.Contains("login") || issue.Contains("password") || issue.Contains("reset") || issue.Contains("workday"))
            {
                category = "Login / Account Access";
                priority = "Medium";
                team = "IT Support";
                summary = "User cannot log into an account or system and may need password or session troubleshooting.";
                response = "Please try clearing browser cookies or resetting your password. If the issue continues, IT can check your SSO settings.";
                confidence = "90%";
            }

            else if (issue.Contains("wifi") || issue.Contains("internet") || issue.Contains("network") || issue.Contains("connection"))
            {
                category = "Network Issue";
                priority = "Medium";
                team = "IT Support";
                summary = "User is experiencing a network or internet connection issue.";
                response = "Please restart the device, check the WiFi connection, and verify that the network is available. If the issue continues, IT can troubleshoot the connection.";
                confidence = "88%";
            }
            else if (issue.Contains("email") || issue.Contains("outlook") || issue.Contains("inbox") || issue.Contains("send email") || issue.Contains("receive email"))
            {
                category = "Email / Outlook Issue";
                priority = "Medium";
                team = "IT Support";
                summary = "User is experiencing an email-related issue, such as sending, receiving, or accessing messages.";
                response = "Please check the internet connection, restart Outlook, and confirm whether the user can access email through the web version. If the issue continues, IT can check the mailbox settings.";
                confidence = "88%";
            }
            else if (issue.Contains("install") || issue.Contains("installation") || issue.Contains("software") || issue.Contains("app") || issue.Contains("application"))
            {
                category = "Software Installation Issue";
                priority = "Medium";
                team = "Application Support";
                summary = "User is experiencing an issue installing or accessing software.";
                response = "Please confirm the software name, check whether the user has permission to install it, and try restarting the device. If the issue continues, Application Support can review the installation or access settings.";
                confidence = "85%";
            }
            else if (issue.Contains("laptop") || issue.Contains("screen") || issue.Contains("keyboard") || issue.Contains("mouse") || issue.Contains("printer"))
            {
                category = "Hardware Issue";
                priority = "Medium";
                team = "IT Support";
                summary = "User is experiencing a hardware-related issue with a device or peripheral.";
                response = "Please check the device connections, restart the device, and confirm whether the hardware is powered on. If the issue continues, IT can inspect or replace the equipment.";
                confidence = "85%";
            }
            else if (issue.Contains("email") || issue.Contains("outlook") || issue.Contains("inbox") || issue.Contains("send email") || issue.Contains("receive email"))
            {
                category = "Email / Outlook Issue";
                priority = "Medium";
                team = "IT Support";
                summary = "User is experiencing an email-related issue, such as sending, receiving, or accessing messages.";
                response = "Please check the internet connection, restart Outlook, and confirm whether the user can access email through the web version. If the issue continues, IT can check the mailbox settings.";
                confidence = "88%";
            }
            else
            {
                category = "General Support";
                priority = "Low";
                team = "Helpdesk";
                summary = "User reported a general support issue.";
                response = "Please collect more details from the user and route the ticket to the appropriate support team.";
                confidence = "50%";
            }
            string ticketId = "TCK-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            string createdTime = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");

            currentTicketId = ticketId;
            currentCreatedTime = createdTime;
            currentCategory = category;
            currentPriority = priority;
            currentConfidence = confidence;
            currentTeam = team;
            currentSummary = summary;
            currentResponse = response;

            currentTicketSaved = false; //every new classified ticket starts as not saved yet

            txtResult.Text =
                "Ticket ID: " + ticketId + Environment.NewLine +
                "Created Time: " + createdTime + Environment.NewLine +
                "Category: " + category + Environment.NewLine +
                "Priority: " + priority + Environment.NewLine +
                "Confidence: " + confidence + Environment.NewLine +
                "Suggested Team: " + team + Environment.NewLine +
                "Summary: " + summary + Environment.NewLine +
                "Suggested Response: " + response;

            TicketHistory.Rows.Add(ticketId, createdTime, category, priority, confidence, team);
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtIssue.Clear();
            txtResult.Clear();
            //txtIssue.Focus();

            currentTicketId = "";
            currentCreatedTime = "";
            currentCategory = "";
            currentPriority = "";
            currentConfidence = "";
            currentTeam = "";
            currentSummary = "";
            currentResponse = "";

            currentTicketSaved = false;//Forget the current ticket. I want to start fresh

            txtIssue.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtResult.Text))
            {
                MessageBox.Show("Please classify a ticket before saving.");
                return;
            }

            if (currentTicketSaved)
            {
                MessageBox.Show("This ticket has already been saved.");
                return;
            }

            string filePath = "tickets.csv";

            bool fileExists = File.Exists(filePath);

            if (!fileExists)
            {
                File.AppendAllText(filePath, "Ticket ID,Created Time,Category,Priority,Confidence,Suggested Team,Summary,Suggested Response" + Environment.NewLine);
            }

            string csvLine =
     CsvEscape(currentTicketId) + "," +
     CsvEscape(currentCreatedTime) + "," +
     CsvEscape(currentCategory) + "," +
     CsvEscape(currentPriority) + "," +
     CsvEscape(currentConfidence) + "," +
     CsvEscape(currentTeam) + "," +
     CsvEscape(currentSummary) + "," +
     CsvEscape(currentResponse);

            File.AppendAllText(filePath, csvLine + Environment.NewLine);

            currentTicketSaved = true;//After saving successfully, mark it as saved

            MessageBox.Show("Ticket saved successfully.");
        }
        private void LoadTicketsFromCsv() // this method lets your app remember old saved tickets after you close and reopen the app.
        {
            string filePath = "tickets.csv"; //The file I want to read is called tickets.csv

            if (!File.Exists(filePath))
            {
                return;
            }

            string[] lines = File.ReadAllLines(filePath);//This reads all lines from tickets.csv

            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');

                for (int j = 0; j < values.Length; j++)
                {
                    values[j] = values[j].Trim('"');
                }
                //Go through every value one by one.
               // Remove the quotation marks from the beginning and end
                if (values.Length >= 6)
                {
                    TicketHistory.Rows.Add(
                        values[0], //values[0] = TCK-001
                        values[1], //values[1] = 05/16/2026
                        values[2], //values[2] = Login
                        values[3], //values[3] = Medium
                        values[4], //values[4] = 90%
                        values[5]  //values[5] = IT Support
                    );
                }
            }
        }

    }
}
//team identifies the correct team.
//currentTeam remembers/saves that team as part of the current ticket, so the Save button can use it later.