namespace Asistencia.Forms
{
    partial class frmAsistencia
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
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            dtpAsistencia = new DateTimePicker();
            txtNumControl = new TextBox();
            label2 = new Label();
            label1 = new Label();
            dgvAsistencia = new DataGridView();
            cmsAsistencia = new ContextMenuStrip(components);
            quitarAsistenciaToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAsistencia).BeginInit();
            cmsAsistencia.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(dtpAsistencia);
            splitContainer1.Panel1.Controls.Add(txtNumControl);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvAsistencia);
            splitContainer1.Size = new Size(576, 450);
            splitContainer1.SplitterDistance = 116;
            splitContainer1.TabIndex = 0;
            // 
            // dtpAsistencia
            // 
            dtpAsistencia.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpAsistencia.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpAsistencia.Format = DateTimePickerFormat.Short;
            dtpAsistencia.Location = new Point(282, 66);
            dtpAsistencia.Name = "dtpAsistencia";
            dtpAsistencia.Size = new Size(134, 29);
            dtpAsistencia.TabIndex = 3;
            dtpAsistencia.ValueChanged += dtpAsistencia_ValueChanged;
            // 
            // txtNumControl
            // 
            txtNumControl.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumControl.Location = new Point(282, 27);
            txtNumControl.Name = "txtNumControl";
            txtNumControl.Size = new Size(207, 29);
            txtNumControl.TabIndex = 2;
            txtNumControl.KeyPress += txtNumControl_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(222, 72);
            label2.Name = "label2";
            label2.Size = new Size(54, 21);
            label2.TabIndex = 1;
            label2.Text = "Fecha";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(28, 30);
            label1.Name = "label1";
            label1.Size = new Size(248, 21);
            label1.TabIndex = 0;
            label1.Text = "Numero de Control del alumno";
            // 
            // dgvAsistencia
            // 
            dgvAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistencia.ContextMenuStrip = cmsAsistencia;
            dgvAsistencia.Dock = DockStyle.Fill;
            dgvAsistencia.Location = new Point(0, 0);
            dgvAsistencia.Name = "dgvAsistencia";
            dgvAsistencia.Size = new Size(576, 330);
            dgvAsistencia.TabIndex = 0;
            // 
            // cmsAsistencia
            // 
            cmsAsistencia.Items.AddRange(new ToolStripItem[] { quitarAsistenciaToolStripMenuItem });
            cmsAsistencia.Name = "cmsAsistencia";
            cmsAsistencia.Size = new Size(181, 48);
            // 
            // quitarAsistenciaToolStripMenuItem
            // 
            quitarAsistenciaToolStripMenuItem.Name = "quitarAsistenciaToolStripMenuItem";
            quitarAsistenciaToolStripMenuItem.Size = new Size(180, 22);
            quitarAsistenciaToolStripMenuItem.Text = "Quitar Asistencia";
            quitarAsistenciaToolStripMenuItem.Click += quitarAsistenciaToolStripMenuItem_Click;
            // 
            // frmAsistencia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(576, 450);
            Controls.Add(splitContainer1);
            Name = "frmAsistencia";
            Text = "Asistencia";
            Load += frmAsistencia_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAsistencia).EndInit();
            cmsAsistencia.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private DateTimePicker dtpAsistencia;
        private TextBox txtNumControl;
        private Label label2;
        private Label label1;
        private DataGridView dgvAsistencia;
        private ContextMenuStrip cmsAsistencia;
        private ToolStripMenuItem quitarAsistenciaToolStripMenuItem;
    }
}