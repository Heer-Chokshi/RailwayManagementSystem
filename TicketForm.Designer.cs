namespace WinFormsApp1
{
    partial class TicketForm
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
            lblTicketNo = new Label();
            lblTrainName = new Label();
            lblTrainNo = new Label();
            lblPassenger = new Label();
            lblAge = new Label();
            lblStatus = new Label();
            lblSeatno = new Label();
            button1 = new Button();
            SuspendLayout();

            // label1 — Title
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(328, 58);
            label1.Name = "label1";
            label1.Size = new Size(188, 28);
            label1.TabIndex = 0;
            label1.Text = "Railway Ticket";
            label1.Click += label1_Click;

            // lblTicketNo
            lblTicketNo.AutoSize = true;
            lblTicketNo.Location = new Point(68, 105);
            lblTicketNo.Name = "lblTicketNo";
            lblTicketNo.Size = new Size(90, 25);
            lblTicketNo.TabIndex = 1;
            lblTicketNo.Text = "Ticket No:";

            // lblTrainName
            lblTrainName.AutoSize = true;
            lblTrainName.Location = new Point(68, 202);
            lblTrainName.Name = "lblTrainName";
            lblTrainName.Size = new Size(104, 25);
            lblTrainName.TabIndex = 3;
            lblTrainName.Text = "Train Name:";

            // lblTrainNo
            lblTrainNo.AutoSize = true;
            lblTrainNo.Location = new Point(68, 245);
            lblTrainNo.Name = "lblTrainNo";
            lblTrainNo.Size = new Size(81, 25);
            lblTrainNo.TabIndex = 4;
            lblTrainNo.Text = "Train No:";

            // lblPassenger
            lblPassenger.AutoSize = true;
            lblPassenger.Location = new Point(68, 289);
            lblPassenger.Name = "lblPassenger";
            lblPassenger.Size = new Size(95, 25);
            lblPassenger.TabIndex = 5;
            lblPassenger.Text = "Passenger:";

            // lblAge
            lblAge.AutoSize = true;
            lblAge.Location = new Point(68, 333);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(48, 25);
            lblAge.TabIndex = 6;
            lblAge.Text = "Age:";
            lblAge.Click += label2_Click;

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = SystemColors.ActiveCaptionText;
            lblStatus.Location = new Point(464, 161);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(70, 25);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status:";
            lblStatus.Click += label2_Click_1;

            // lblSeatno
            lblSeatno.AutoSize = true;
            lblSeatno.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeatno.ForeColor = SystemColors.ActiveCaptionText;
            lblSeatno.Location = new Point(464, 218);
            lblSeatno.Name = "lblSeatno";
            lblSeatno.Size = new Size(89, 25);
            lblSeatno.TabIndex = 8;
            lblSeatno.Text = "Seat No.:";

            // button1 — Close
            button1.BackColor = Color.LightCoral;
            button1.Location = new Point(597, 333);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 9;
            button1.Text = "Close";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;

            // TicketForm
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(lblSeatno);
            Controls.Add(lblStatus);
            Controls.Add(lblAge);
            Controls.Add(lblPassenger);
            Controls.Add(lblTrainNo);
            Controls.Add(lblTrainName);
            Controls.Add(lblTicketNo);
            Controls.Add(label1);
            Name = "TicketForm";
            Text = "Ticket";
            Load += TicketForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblTicketNo;
        private Label lblTrainName;
        private Label lblTrainNo;
        private Label lblPassenger;
        private Label lblAge;
        private Label lblStatus;
        private Label lblSeatno;
        private Button button1;
    }
}