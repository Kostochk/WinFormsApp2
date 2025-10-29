namespace WinFormsApp2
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
            processTable = new TextBox();
            StartProcess = new Button();
            StopProcess = new Button();
            updateProcessList = new Button();
            SuspendLayout();
            // 
            // processTable
            // 
            processTable.Location = new Point(12, 84);
            processTable.Name = "processTable";
            processTable.Size = new Size(776, 23);
            processTable.TabIndex = 0;
            // 
            // StartProcess
            // 
            StartProcess.Location = new Point(209, 149);
            StartProcess.Name = "StartProcess";
            StartProcess.Size = new Size(271, 23);
            StartProcess.TabIndex = 1;
            StartProcess.Text = "button1";
            StartProcess.UseVisualStyleBackColor = true;
            // 
            // StopProcess
            // 
            StopProcess.Location = new Point(209, 178);
            StopProcess.Name = "StopProcess";
            StopProcess.Size = new Size(271, 23);
            StopProcess.TabIndex = 2;
            StopProcess.Text = "button2";
            StopProcess.UseVisualStyleBackColor = true;
            // 
            // updateProcessList
            // 
            updateProcessList.Location = new Point(209, 218);
            updateProcessList.Name = "updateProcessList";
            updateProcessList.Size = new Size(271, 40);
            updateProcessList.TabIndex = 3;
            updateProcessList.Text = "button3";
            updateProcessList.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(updateProcessList);
            Controls.Add(StopProcess);
            Controls.Add(StartProcess);
            Controls.Add(processTable);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox processTable;
        private Button StartProcess;
        private Button StopProcess;
        private Button updateProcessList;
    }
}
