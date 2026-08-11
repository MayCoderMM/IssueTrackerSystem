namespace IssueTracker.WinFormsApp
{
    partial class IssueControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelFilter = new Panel();
            panelIssueForm = new Panel();
            SuspendLayout();
            // 
            // panelFilter
            // 
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Location = new Point(0, 0);
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(478, 210);
            panelFilter.TabIndex = 0;
            // 
            // panelIssueForm
            // 
            panelIssueForm.Dock = DockStyle.Top;
            panelIssueForm.Location = new Point(0, 210);
            panelIssueForm.Name = "panelIssueForm";
            panelIssueForm.Size = new Size(478, 210);
            panelIssueForm.TabIndex = 1;
            // 
            // IssueControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelIssueForm);
            Controls.Add(panelFilter);
            Name = "IssueControl";
            Size = new Size(478, 515);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFilter;
        private Panel panelIssueForm;
    }
}
