namespace TimbreVirtual
{
    partial class FrmDoctor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDoctor));
            this.lblDoctor = new DevExpress.XtraEditors.LabelControl();
            this.btnDisponible = new DevExpress.XtraEditors.SimpleButton();
            this.lblConsultorio = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.btnEditarInfo = new DevExpress.XtraEditors.SimpleButton();
            this.btnOcupado = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // lblDoctor
            // 
            this.lblDoctor.Location = new System.Drawing.Point(93, 12);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(63, 13);
            this.lblDoctor.TabIndex = 0;
            this.lblDoctor.Text = "labelControl1";
            // 
            // btnDisponible
            // 
            this.btnDisponible.Location = new System.Drawing.Point(167, 101);
            this.btnDisponible.Name = "btnDisponible";
            this.btnDisponible.Size = new System.Drawing.Size(119, 23);
            this.btnDisponible.TabIndex = 1;
            this.btnDisponible.Text = "DISPONIBLE";
            this.btnDisponible.Click += new System.EventHandler(this.btnDisponible_Click);
            // 
            // lblConsultorio
            // 
            this.lblConsultorio.Location = new System.Drawing.Point(93, 45);
            this.lblConsultorio.Name = "lblConsultorio";
            this.lblConsultorio.Size = new System.Drawing.Size(63, 13);
            this.lblConsultorio.TabIndex = 2;
            this.lblConsultorio.Text = "labelControl2";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 45);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(58, 13);
            this.labelControl1.TabIndex = 3;
            this.labelControl1.Text = "Consultorio:";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(12, 12);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(33, 13);
            this.labelControl2.TabIndex = 4;
            this.labelControl2.Text = "Médico";
            // 
            // btnEditarInfo
            // 
            this.btnEditarInfo.Location = new System.Drawing.Point(183, 12);
            this.btnEditarInfo.Name = "btnEditarInfo";
            this.btnEditarInfo.Size = new System.Drawing.Size(103, 23);
            this.btnEditarInfo.TabIndex = 5;
            this.btnEditarInfo.Text = "EDITAR MÉDICO";
            this.btnEditarInfo.Click += new System.EventHandler(this.btnEditarInfo_Click);
            // 
            // btnOcupado
            // 
            this.btnOcupado.Location = new System.Drawing.Point(12, 104);
            this.btnOcupado.Name = "btnOcupado";
            this.btnOcupado.Size = new System.Drawing.Size(119, 23);
            this.btnOcupado.TabIndex = 6;
            this.btnOcupado.Text = "OCUPADO";
            this.btnOcupado.Click += new System.EventHandler(this.btnOcupado_Click);
            // 
            // FrmDoctor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(298, 139);
            this.Controls.Add(this.btnOcupado);
            this.Controls.Add(this.btnEditarInfo);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.lblConsultorio);
            this.Controls.Add(this.btnDisponible);
            this.Controls.Add(this.lblDoctor);
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("FrmDoctor.IconOptions.Image")));
            this.Name = "FrmDoctor";
            this.Text = "Timbre Virtual";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmDoctor_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblDoctor;
        private DevExpress.XtraEditors.SimpleButton btnDisponible;
        private DevExpress.XtraEditors.LabelControl lblConsultorio;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.SimpleButton btnEditarInfo;
        private DevExpress.XtraEditors.SimpleButton btnOcupado;
    }
}