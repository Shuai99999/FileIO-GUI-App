namespace FileIO_GUI_App
{
    partial class Form_FileIOGUI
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
            lbl_firstName = new Label();
            lbl_lastName = new Label();
            lbl_url = new Label();
            txt_firstName = new TextBox();
            txt_lastName = new TextBox();
            txt_url = new TextBox();
            btn_addToList = new Button();
            btn_saveToFile = new Button();
            btn_readFromFile = new Button();
            listBox_content = new ListBox();
            SuspendLayout();
            // 
            // lbl_firstName
            // 
            lbl_firstName.AutoSize = true;
            lbl_firstName.Location = new Point(55, 27);
            lbl_firstName.Name = "lbl_firstName";
            lbl_firstName.Size = new Size(64, 15);
            lbl_firstName.TabIndex = 0;
            lbl_firstName.Text = "FirstName:";
            // 
            // lbl_lastName
            // 
            lbl_lastName.AutoSize = true;
            lbl_lastName.Location = new Point(55, 67);
            lbl_lastName.Name = "lbl_lastName";
            lbl_lastName.Size = new Size(63, 15);
            lbl_lastName.TabIndex = 1;
            lbl_lastName.Text = "LastName:";
            // 
            // lbl_url
            // 
            lbl_url.AutoSize = true;
            lbl_url.Location = new Point(55, 107);
            lbl_url.Name = "lbl_url";
            lbl_url.Size = new Size(31, 15);
            lbl_url.TabIndex = 2;
            lbl_url.Text = "URL:";
            // 
            // txt_firstName
            // 
            txt_firstName.Location = new Point(137, 24);
            txt_firstName.Name = "txt_firstName";
            txt_firstName.Size = new Size(169, 23);
            txt_firstName.TabIndex = 3;
            // 
            // txt_lastName
            // 
            txt_lastName.Location = new Point(137, 64);
            txt_lastName.Name = "txt_lastName";
            txt_lastName.Size = new Size(169, 23);
            txt_lastName.TabIndex = 4;
            // 
            // txt_url
            // 
            txt_url.Location = new Point(137, 104);
            txt_url.Name = "txt_url";
            txt_url.Size = new Size(169, 23);
            txt_url.TabIndex = 5;
            // 
            // btn_addToList
            // 
            btn_addToList.Location = new Point(182, 154);
            btn_addToList.Name = "btn_addToList";
            btn_addToList.Size = new Size(124, 30);
            btn_addToList.TabIndex = 6;
            btn_addToList.Text = "Add to list -->";
            btn_addToList.UseVisualStyleBackColor = true;
            btn_addToList.Click += btn_addToList_Click;
            // 
            // btn_saveToFile
            // 
            btn_saveToFile.Location = new Point(147, 247);
            btn_saveToFile.Name = "btn_saveToFile";
            btn_saveToFile.Size = new Size(129, 30);
            btn_saveToFile.TabIndex = 7;
            btn_saveToFile.Text = "Save to File";
            btn_saveToFile.UseVisualStyleBackColor = true;
            btn_saveToFile.Click += btn_saveToFile_Click;
            // 
            // btn_readFromFile
            // 
            btn_readFromFile.Location = new Point(147, 295);
            btn_readFromFile.Name = "btn_readFromFile";
            btn_readFromFile.Size = new Size(129, 30);
            btn_readFromFile.TabIndex = 8;
            btn_readFromFile.Text = "Read from File";
            btn_readFromFile.UseVisualStyleBackColor = true;
            btn_readFromFile.Click += btn_readFromFile_Click;
            // 
            // listBox_content
            // 
            listBox_content.FormattingEnabled = true;
            listBox_content.ItemHeight = 15;
            listBox_content.Location = new Point(349, 24);
            listBox_content.Name = "listBox_content";
            listBox_content.Size = new Size(420, 379);
            listBox_content.TabIndex = 9;
            // 
            // Form_FileIOGUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 431);
            Controls.Add(listBox_content);
            Controls.Add(btn_readFromFile);
            Controls.Add(btn_saveToFile);
            Controls.Add(btn_addToList);
            Controls.Add(txt_url);
            Controls.Add(txt_lastName);
            Controls.Add(txt_firstName);
            Controls.Add(lbl_url);
            Controls.Add(lbl_lastName);
            Controls.Add(lbl_firstName);
            Name = "Form_FileIOGUI";
            Text = "File IO GUI";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_firstName;
        private Label lbl_lastName;
        private Label lbl_url;
        private TextBox txt_firstName;
        private TextBox txt_lastName;
        private TextBox txt_url;
        private Button btn_addToList;
        private Button btn_saveToFile;
        private Button btn_readFromFile;
        private ListBox listBox_content;
    }
}
