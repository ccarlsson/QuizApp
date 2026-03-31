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
            labelQuestion = new Label();
            buttonStart = new Button();
            buttonAnswer1 = new Button();
            buttonAnswer2 = new Button();
            buttonAnswer3 = new Button();
            buttonAnswer4 = new Button();
            buttonNext = new Button();
            labelScore = new Label();
            labelTimer = new Label();
            SuspendLayout();
            // 
            // labelQuestion
            // 
            labelQuestion.Location = new Point(32, 24);
            labelQuestion.Name = "labelQuestion";
            labelQuestion.Size = new Size(706, 120);
            labelQuestion.TabIndex = 0;
            labelQuestion.Text = "Frågetext kommer här";
            labelQuestion.Font = new Font(labelQuestion.Font.FontFamily, 12);
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(32, 360);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(112, 34);
            buttonStart.TabIndex = 1;
            buttonStart.Text = "Starta quiz";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonAnswer1
            // 
            buttonAnswer1.Location = new Point(32, 160);
            buttonAnswer1.Name = "buttonAnswer1";
            buttonAnswer1.Size = new Size(340, 48);
            buttonAnswer1.TabIndex = 2;
            buttonAnswer1.UseVisualStyleBackColor = true;
            buttonAnswer1.Click += answerButton_Click;
            // 
            // buttonAnswer2
            // 
            buttonAnswer2.Location = new Point(398, 160);
            buttonAnswer2.Name = "buttonAnswer2";
            buttonAnswer2.Size = new Size(340, 48);
            buttonAnswer2.TabIndex = 3;
            buttonAnswer2.UseVisualStyleBackColor = true;
            buttonAnswer2.Click += answerButton_Click;
            // 
            // buttonAnswer3
            // 
            buttonAnswer3.Location = new Point(32, 224);
            buttonAnswer3.Name = "buttonAnswer3";
            buttonAnswer3.Size = new Size(340, 48);
            buttonAnswer3.TabIndex = 4;
            buttonAnswer3.UseVisualStyleBackColor = true;
            buttonAnswer3.Click += answerButton_Click;
            // 
            // buttonAnswer4
            // 
            buttonAnswer4.Location = new Point(398, 224);
            buttonAnswer4.Name = "buttonAnswer4";
            buttonAnswer4.Size = new Size(340, 48);
            buttonAnswer4.TabIndex = 5;
            buttonAnswer4.UseVisualStyleBackColor = true;
            buttonAnswer4.Click += answerButton_Click;
            // 
            // buttonNext
            // 
            buttonNext.Location = new Point(626, 360);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(112, 34);
            buttonNext.TabIndex = 6;
            buttonNext.Text = "Nästa";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            // 
            // labelScore
            // 
            labelScore.Location = new Point(32, 320);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(200, 24);
            labelScore.TabIndex = 7;
            labelScore.Text = "Poäng: 0";
            // 
            // labelTimer
            // 
            labelTimer.Location = new Point(626, 320);
            labelTimer.Name = "labelTimer";
            labelTimer.Size = new Size(120, 24);
            labelTimer.TabIndex = 8;
            labelTimer.Text = "Tid: 0s";
            // 
            // (old button1 removed)
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonNext);
            Controls.Add(buttonAnswer4);
            Controls.Add(buttonAnswer3);
            Controls.Add(buttonAnswer2);
            Controls.Add(buttonAnswer1);
            Controls.Add(buttonStart);
            Controls.Add(labelTimer);
            Controls.Add(labelScore);
            Controls.Add(labelQuestion);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Label labelQuestion;
        private Button buttonStart;
        private Button buttonAnswer1;
        private Button buttonAnswer2;
        private Button buttonAnswer3;
        private Button buttonAnswer4;
        private Button buttonNext;
        private Label labelScore;
        private Label labelTimer;
    }
}
