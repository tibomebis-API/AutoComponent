namespace v1_AutoComponent
{
    partial class v1AutoComponent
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
            this.button_Save = new System.Windows.Forms.Button();
            this.button_OK = new System.Windows.Forms.Button();
            this.button_Laad = new System.Windows.Forms.Button();
            this.button_OpslaanAls = new System.Windows.Forms.Button();
            this.combo_Types = new System.Windows.Forms.ComboBox();
            this.button_Opslaan = new System.Windows.Forms.Button();
            this.text_NaamOpslaan = new System.Windows.Forms.TextBox();
            this.button_Genereer = new System.Windows.Forms.Button();
            this.listBox_Data = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // button_Save
            // 
            this.button_Save.Location = new System.Drawing.Point(12, 59);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(181, 62);
            this.button_Save.TabIndex = 0;
            this.button_Save.Text = "Save geselcteerde componenten";
            this.button_Save.UseVisualStyleBackColor = true;
            // 
            // button_OK
            // 
            this.button_OK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_OK.Location = new System.Drawing.Point(12, 562);
            this.button_OK.Name = "button_OK";
            this.button_OK.Size = new System.Drawing.Size(105, 37);
            this.button_OK.TabIndex = 1;
            this.button_OK.Text = "OK";
            this.button_OK.UseVisualStyleBackColor = true;
            this.button_OK.Click += new System.EventHandler(this.button_OK_Click);
            // 
            // button_Laad
            // 
            this.button_Laad.Location = new System.Drawing.Point(123, 12);
            this.button_Laad.Name = "button_Laad";
            this.button_Laad.Size = new System.Drawing.Size(93, 34);
            this.button_Laad.TabIndex = 2;
            this.button_Laad.Text = "Laad";
            this.button_Laad.UseVisualStyleBackColor = true;
            // 
            // button_OpslaanAls
            // 
            this.button_OpslaanAls.Location = new System.Drawing.Point(542, 16);
            this.button_OpslaanAls.Name = "button_OpslaanAls";
            this.button_OpslaanAls.Size = new System.Drawing.Size(131, 30);
            this.button_OpslaanAls.TabIndex = 3;
            this.button_OpslaanAls.Text = "Opslaan als";
            this.button_OpslaanAls.UseVisualStyleBackColor = true;
            // 
            // combo_Types
            // 
            this.combo_Types.FormattingEnabled = true;
            this.combo_Types.Location = new System.Drawing.Point(222, 16);
            this.combo_Types.Name = "combo_Types";
            this.combo_Types.Size = new System.Drawing.Size(314, 28);
            this.combo_Types.TabIndex = 4;
            // 
            // button_Opslaan
            // 
            this.button_Opslaan.Location = new System.Drawing.Point(13, 12);
            this.button_Opslaan.Name = "button_Opslaan";
            this.button_Opslaan.Size = new System.Drawing.Size(104, 34);
            this.button_Opslaan.TabIndex = 5;
            this.button_Opslaan.Text = "Opslaan";
            this.button_Opslaan.UseVisualStyleBackColor = true;
            // 
            // text_NaamOpslaan
            // 
            this.text_NaamOpslaan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.text_NaamOpslaan.Location = new System.Drawing.Point(679, 18);
            this.text_NaamOpslaan.Name = "text_NaamOpslaan";
            this.text_NaamOpslaan.Size = new System.Drawing.Size(462, 26);
            this.text_NaamOpslaan.TabIndex = 6;
            // 
            // button_Genereer
            // 
            this.button_Genereer.Location = new System.Drawing.Point(199, 59);
            this.button_Genereer.Name = "button_Genereer";
            this.button_Genereer.Size = new System.Drawing.Size(181, 62);
            this.button_Genereer.TabIndex = 7;
            this.button_Genereer.Text = "Genereer componenten";
            this.button_Genereer.UseVisualStyleBackColor = true;
            // 
            // listBox_Data
            // 
            this.listBox_Data.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox_Data.FormattingEnabled = true;
            this.listBox_Data.ItemHeight = 20;
            this.listBox_Data.Location = new System.Drawing.Point(13, 127);
            this.listBox_Data.Name = "listBox_Data";
            this.listBox_Data.Size = new System.Drawing.Size(1128, 404);
            this.listBox_Data.TabIndex = 8;
            // 
            // v1AutoComponent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 602);
            this.Controls.Add(this.listBox_Data);
            this.Controls.Add(this.button_Genereer);
            this.Controls.Add(this.text_NaamOpslaan);
            this.Controls.Add(this.button_Opslaan);
            this.Controls.Add(this.combo_Types);
            this.Controls.Add(this.button_OpslaanAls);
            this.Controls.Add(this.button_Laad);
            this.Controls.Add(this.button_OK);
            this.Controls.Add(this.button_Save);
            this.Name = "v1AutoComponent";
            this.Text = "Auto Component";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Save;
        private System.Windows.Forms.Button button_OK;
        private System.Windows.Forms.Button button_Laad;
        private System.Windows.Forms.Button button_OpslaanAls;
        private System.Windows.Forms.ComboBox combo_Types;
        private System.Windows.Forms.Button button_Opslaan;
        private System.Windows.Forms.TextBox text_NaamOpslaan;
        private System.Windows.Forms.Button button_Genereer;
        private System.Windows.Forms.ListBox listBox_Data;
    }
}

