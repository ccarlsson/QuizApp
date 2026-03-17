namespace QuizApp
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
            label1 = new Label();
            lblScore = new Label();
            lblQuestion = new Label();
            btnNext = new Button();
            groupBox1 = new GroupBox();
            rbAnswerOne = new RadioButton();
            rbAnswerTwo = new RadioButton();
            rbAnswerThree = new RadioButton();
            rbAnswerFour = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            label1.Location = new Point(246, 9);
            label1.Name = "label1";
            label1.Size = new Size(275, 74);
            label1.TabIndex = 0;
            label1.Text = "Quiz App";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 15F);
            lblScore.Location = new Point(598, 9);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(62, 41);
            lblScore.TabIndex = 1;
            lblScore.Text = "3/5";
            lblScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(33, 128);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(59, 25);
            lblQuestion.TabIndex = 2;
            lblQuestion.Text = "label3";
            // 
            // btnNext
            // 
            btnNext.Location = new Point(661, 386);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(112, 34);
            btnNext.TabIndex = 7;
            btnNext.Text = "Nästa fråga";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbAnswerFour);
            groupBox1.Controls.Add(rbAnswerThree);
            groupBox1.Controls.Add(rbAnswerTwo);
            groupBox1.Controls.Add(rbAnswerOne);
            groupBox1.Location = new Point(42, 181);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(598, 239);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Alternativ";
            // 
            // rbAnswerOne
            // 
            rbAnswerOne.AutoSize = true;
            rbAnswerOne.Location = new Point(33, 30);
            rbAnswerOne.Name = "rbAnswerOne";
            rbAnswerOne.Size = new Size(141, 29);
            rbAnswerOne.TabIndex = 0;
            rbAnswerOne.TabStop = true;
            rbAnswerOne.Text = "radioButton1";
            rbAnswerOne.UseVisualStyleBackColor = true;
            // 
            // rbAnswerTwo
            // 
            rbAnswerTwo.AutoSize = true;
            rbAnswerTwo.Location = new Point(33, 82);
            rbAnswerTwo.Name = "rbAnswerTwo";
            rbAnswerTwo.Size = new Size(141, 29);
            rbAnswerTwo.TabIndex = 1;
            rbAnswerTwo.TabStop = true;
            rbAnswerTwo.Text = "radioButton2";
            rbAnswerTwo.UseVisualStyleBackColor = true;
            // 
            // rbAnswerThree
            // 
            rbAnswerThree.AutoSize = true;
            rbAnswerThree.Location = new Point(33, 133);
            rbAnswerThree.Name = "rbAnswerThree";
            rbAnswerThree.Size = new Size(141, 29);
            rbAnswerThree.TabIndex = 2;
            rbAnswerThree.TabStop = true;
            rbAnswerThree.Text = "radioButton3";
            rbAnswerThree.UseVisualStyleBackColor = true;
            // 
            // rbAnswerFour
            // 
            rbAnswerFour.AutoSize = true;
            rbAnswerFour.Location = new Point(33, 181);
            rbAnswerFour.Name = "rbAnswerFour";
            rbAnswerFour.Size = new Size(141, 29);
            rbAnswerFour.TabIndex = 3;
            rbAnswerFour.TabStop = true;
            rbAnswerFour.Text = "radioButton4";
            rbAnswerFour.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(btnNext);
            Controls.Add(lblQuestion);
            Controls.Add(lblScore);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblScore;
        private Label lblQuestion;
        private Button btnNext;
        private GroupBox groupBox1;
        private RadioButton rbAnswerFour;
        private RadioButton rbAnswerThree;
        private RadioButton rbAnswerTwo;
        private RadioButton rbAnswerOne;
    }
}
