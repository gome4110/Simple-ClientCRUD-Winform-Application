namespace WinFormsAppCRUD
{
    partial class CreatedEditForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbTitle = new Label();
            label1 = new Label();
            firstnameLabel = new Label();
            tbFirstName = new TextBox();
            lastnameLabel = new Label();
            emailLabel = new Label();
            phoneLabel = new Label();
            addressLabel = new Label();
            tbLastName = new TextBox();
            tbEmail = new TextBox();
            tbPhone = new TextBox();
            tbAddress = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            lbId = new Label();
            SuspendLayout();
            // 
            // lbTitle
            // 
            lbTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTitle.Location = new Point(12, 9);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(774, 38);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "Create Client";
            lbTitle.TextAlign = ContentAlignment.MiddleCenter;
            lbTitle.UseMnemonic = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(100, 72);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 1;
            label1.Text = "Client ID";
            // 
            // firstnameLabel
            // 
            firstnameLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            firstnameLabel.AutoSize = true;
            firstnameLabel.Location = new Point(102, 118);
            firstnameLabel.Name = "firstnameLabel";
            firstnameLabel.Size = new Size(64, 15);
            firstnameLabel.TabIndex = 3;
            firstnameLabel.Text = "First Name";
            // 
            // tbFirstName
            // 
            tbFirstName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbFirstName.Location = new Point(260, 115);
            tbFirstName.Name = "tbFirstName";
            tbFirstName.Size = new Size(360, 23);
            tbFirstName.TabIndex = 4;
            // 
            // lastnameLabel
            // 
            lastnameLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lastnameLabel.AutoSize = true;
            lastnameLabel.Location = new Point(102, 166);
            lastnameLabel.Name = "lastnameLabel";
            lastnameLabel.Size = new Size(63, 15);
            lastnameLabel.TabIndex = 5;
            lastnameLabel.Text = "Last Name";
            // 
            // emailLabel
            // 
            emailLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(102, 214);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(36, 15);
            emailLabel.TabIndex = 6;
            emailLabel.Text = "Email";
            // 
            // phoneLabel
            // 
            phoneLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new Point(100, 263);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(41, 15);
            phoneLabel.TabIndex = 7;
            phoneLabel.Text = "Phone";
            // 
            // addressLabel
            // 
            addressLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            addressLabel.AutoSize = true;
            addressLabel.Location = new Point(100, 309);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(49, 15);
            addressLabel.TabIndex = 8;
            addressLabel.Text = "Address";
            // 
            // tbLastName
            // 
            tbLastName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbLastName.Location = new Point(260, 163);
            tbLastName.Name = "tbLastName";
            tbLastName.Size = new Size(360, 23);
            tbLastName.TabIndex = 9;
            // 
            // tbEmail
            // 
            tbEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbEmail.Location = new Point(260, 211);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(360, 23);
            tbEmail.TabIndex = 10;
            // 
            // tbPhone
            // 
            tbPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbPhone.Location = new Point(260, 260);
            tbPhone.Name = "tbPhone";
            tbPhone.Size = new Size(360, 23);
            tbPhone.TabIndex = 11;
            // 
            // tbAddress
            // 
            tbAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbAddress.Location = new Point(260, 306);
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(360, 23);
            tbAddress.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSave.Location = new Point(313, 387);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(73, 23);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCancel.Location = new Point(495, 387);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(73, 23);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lbId
            // 
            lbId.AutoSize = true;
            lbId.Location = new Point(260, 72);
            lbId.Name = "lbId";
            lbId.Size = new Size(0, 15);
            lbId.TabIndex = 15;
            // 
            // CreatedEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(798, 450);
            Controls.Add(lbId);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(tbAddress);
            Controls.Add(tbPhone);
            Controls.Add(tbEmail);
            Controls.Add(tbLastName);
            Controls.Add(addressLabel);
            Controls.Add(phoneLabel);
            Controls.Add(emailLabel);
            Controls.Add(lastnameLabel);
            Controls.Add(tbFirstName);
            Controls.Add(firstnameLabel);
            Controls.Add(label1);
            Controls.Add(lbTitle);
            Name = "CreatedEditForm";
            Text = "Create Client";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTitle;
        private Label label1;
        private Label firstnameLabel;
        private TextBox tbFirstName;
        private Label lastnameLabel;
        private Label emailLabel;
        private Label phoneLabel;
        private Label addressLabel;
        private TextBox tbLastName;
        private TextBox tbEmail;
        private TextBox tbPhone;
        private TextBox tbAddress;
        private Button btnSave;
        private Button btnCancel;
        private Label lbId;
    }
}