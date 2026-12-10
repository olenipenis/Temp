namespace LabWork25
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            sessionStartlabel = new Label();
            cinemaLabel = new Label();
            hallLabel = new Label();
            rowLabel = new Label();
            placeLabel = new Label();
            sessionStart = new Label();
            cinema = new Label();
            hall = new Label();
            row = new Label();
            place = new Label();
            pictureBox2 = new PictureBox();
            filmName = new Label();
            ticketLabel = new Label();
            ticket = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.scissorpun;
            pictureBox1.Location = new Point(61, 258);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(485, 76);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // sessionStartlabel
            // 
            sessionStartlabel.AutoSize = true;
            sessionStartlabel.Location = new Point(60, 128);
            sessionStartlabel.Name = "sessionStartlabel";
            sessionStartlabel.Size = new Size(92, 15);
            sessionStartlabel.TabIndex = 2;
            sessionStartlabel.Text = "Начало сеанса:";
            sessionStartlabel.Click += label1_Click;
            // 
            // cinemaLabel
            // 
            cinemaLabel.AutoSize = true;
            cinemaLabel.Location = new Point(60, 154);
            cinemaLabel.Name = "cinemaLabel";
            cinemaLabel.Size = new Size(67, 15);
            cinemaLabel.TabIndex = 3;
            cinemaLabel.Text = "Кинотеатр:";
            // 
            // hallLabel
            // 
            hallLabel.AutoSize = true;
            hallLabel.Location = new Point(60, 182);
            hallLabel.Name = "hallLabel";
            hallLabel.Size = new Size(30, 15);
            hallLabel.TabIndex = 4;
            hallLabel.Text = "Зал:";
            // 
            // rowLabel
            // 
            rowLabel.AutoSize = true;
            rowLabel.Location = new Point(60, 211);
            rowLabel.Name = "rowLabel";
            rowLabel.Size = new Size(29, 15);
            rowLabel.TabIndex = 5;
            rowLabel.Text = "Ряд:";
            // 
            // placeLabel
            // 
            placeLabel.AutoSize = true;
            placeLabel.Location = new Point(219, 211);
            placeLabel.Name = "placeLabel";
            placeLabel.Size = new Size(45, 15);
            placeLabel.TabIndex = 6;
            placeLabel.Text = "Место:";
            // 
            // sessionStart
            // 
            sessionStart.AutoSize = true;
            sessionStart.Location = new Point(158, 128);
            sessionStart.Name = "sessionStart";
            sessionStart.Size = new Size(38, 15);
            sessionStart.TabIndex = 7;
            sessionStart.Text = "label1";
            sessionStart.Click += sessionStart_Click;
            // 
            // cinema
            // 
            cinema.AutoSize = true;
            cinema.Location = new Point(133, 154);
            cinema.Name = "cinema";
            cinema.Size = new Size(38, 15);
            cinema.TabIndex = 8;
            cinema.Text = "label6";
            // 
            // hall
            // 
            hall.AutoSize = true;
            hall.Location = new Point(91, 182);
            hall.Name = "hall";
            hall.Size = new Size(38, 15);
            hall.TabIndex = 9;
            hall.Text = "label7";
            // 
            // row
            // 
            row.AutoSize = true;
            row.Location = new Point(91, 211);
            row.Name = "row";
            row.Size = new Size(38, 15);
            row.TabIndex = 10;
            row.Text = "label8";
            // 
            // place
            // 
            place.AutoSize = true;
            place.Location = new Point(264, 211);
            place.Name = "place";
            place.Size = new Size(38, 15);
            place.TabIndex = 11;
            place.Text = "label9";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.absolutecinema;
            pictureBox2.Location = new Point(60, 27);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(68, 80);
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            // 
            // filmName
            // 
            filmName.AutoSize = true;
            filmName.Location = new Point(158, 77);
            filmName.Name = "filmName";
            filmName.Size = new Size(38, 15);
            filmName.TabIndex = 13;
            filmName.Text = "label1";
            // 
            // ticketLabel
            // 
            ticketLabel.AutoSize = true;
            ticketLabel.Location = new Point(158, 38);
            ticketLabel.Name = "ticketLabel";
            ticketLabel.Size = new Size(55, 15);
            ticketLabel.TabIndex = 14;
            ticketLabel.Text = "Билет №";
            // 
            // ticket
            // 
            ticket.AutoSize = true;
            ticket.Location = new Point(219, 38);
            ticket.Name = "ticket";
            ticket.Size = new Size(38, 15);
            ticket.TabIndex = 15;
            ticket.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(603, 372);
            Controls.Add(ticket);
            Controls.Add(ticketLabel);
            Controls.Add(filmName);
            Controls.Add(pictureBox2);
            Controls.Add(place);
            Controls.Add(row);
            Controls.Add(hall);
            Controls.Add(cinema);
            Controls.Add(sessionStart);
            Controls.Add(placeLabel);
            Controls.Add(rowLabel);
            Controls.Add(hallLabel);
            Controls.Add(cinemaLabel);
            Controls.Add(sessionStartlabel);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox1;
        private Label sessionStartlabel;
        private Label cinemaLabel;
        private Label hallLabel;
        private Label rowLabel;
        private Label placeLabel;
        private Label sessionStart;
        private Label cinema;
        private Label hall;
        private Label row;
        private Label place;
        private PictureBox pictureBox2;
        private Label filmName;
        private Label ticketLabel;
        private Label ticket;
    }
}
