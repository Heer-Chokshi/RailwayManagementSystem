namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            cmbTrain = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            label4 = new Label();
            textBox2 = new TextBox();
            btnBook = new Button();
            btnCancel = new Button();
            label5 = new Label();
            label6 = new Label();
            lstConfirm = new ListBox();
            lstwaiting = new ListBox();
            btnViewTrains = new Button();

            // ⭐ ADDED CONTROLS
            cmbFromStop = new ComboBox();
            cmbToStop = new ComboBox();
            label7 = new Label();
            label8 = new Label();

            SuspendLayout();

            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 15F);
            label1.Location = new Point(167, 9);
            label1.Text = "Railway Management System";
            label1.Click += label1_Click;

            // cmbTrain
            cmbTrain.Location = new Point(25, 102);
            cmbTrain.Size = new Size(220, 33);
            cmbTrain.SelectedIndexChanged += cmbTrain_SelectedIndexChanged;

            // label2
            label2.AutoSize = true;
            label2.Location = new Point(25, 74);
            label2.Text = "Select Train:";

            // label7 (From Stop)
            label7.AutoSize = true;
            label7.Location = new Point(25, 145);
            label7.Text = "Select Boarding Stop:";

            // cmbFromStop
            cmbFromStop.Location = new Point(25, 175);
            cmbFromStop.Size = new Size(220, 33);

            // label8 (To Stop)
            label8.AutoSize = true;
            label8.Location = new Point(25, 215);
            label8.Text = "Select Destination Stop:";

            // cmbToStop
            cmbToStop.Location = new Point(25, 245);
            cmbToStop.Size = new Size(220, 33);

            // label3
            label3.AutoSize = true;
            label3.Location = new Point(310, 102);
            label3.Text = "Passenger Name:";

            // textBox1
            textBox1.Location = new Point(470, 102);
            textBox1.Size = new Size(150, 31);

            // label4
            label4.AutoSize = true;
            label4.Location = new Point(310, 145);
            label4.Text = "Age:";

            // textBox2
            textBox2.Location = new Point(470, 145);
            textBox2.Size = new Size(150, 31);

            // btnBook
            btnBook.BackColor = SystemColors.Highlight;
            btnBook.ForeColor = Color.White;
            btnBook.Location = new Point(310, 200);
            btnBook.Size = new Size(150, 44);
            btnBook.Text = "Book Ticket";
            btnBook.Click += button1_Click;

            // btnCancel
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(470, 200);
            btnCancel.Size = new Size(150, 44);
            btnCancel.Text = "Cancel Ticket";
            btnCancel.Click += btnCancel_Click;

            // label5
            label5.AutoSize = true;
            label5.Location = new Point(650, 74);
            label5.Text = "Confirmed List";

            // lstConfirm
            lstConfirm.Location = new Point(650, 102);
            lstConfirm.Size = new Size(179, 229);

            // label6
            label6.AutoSize = true;
            label6.Location = new Point(850, 74);
            label6.Text = "Waiting List";

            // lstwaiting
            lstwaiting.Location = new Point(850, 102);
            lstwaiting.Size = new Size(179, 229);

            // btnViewTrains
            btnViewTrains.Location = new Point(650, 350);
            btnViewTrains.Size = new Size(179, 42);
            btnViewTrains.Text = "View Train Schedule";
            btnViewTrains.Click += btnViewTrains_Click;

            // Form1
            ClientSize = new Size(1100, 450);
            Controls.Add(label1);
            Controls.Add(cmbTrain);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(cmbFromStop);
            Controls.Add(label8);
            Controls.Add(cmbToStop);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(btnBook);
            Controls.Add(btnCancel);
            Controls.Add(label5);
            Controls.Add(lstConfirm);
            Controls.Add(label6);
            Controls.Add(lstwaiting);
            Controls.Add(btnViewTrains);

            Text = "Arrival:___________";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbTrain;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private Label label4;
        private TextBox textBox2;
        private Button btnBook;
        private Button btnCancel;
        private Label label5;
        private Label label6;
        private ListBox lstConfirm;
        private ListBox lstwaiting;
        private Button btnViewTrains;

        // ⭐ ADDED FIELDS
        private ComboBox cmbFromStop;
        private ComboBox cmbToStop;
        private Label label7;
        private Label label8;
    }
}