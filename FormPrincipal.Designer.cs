namespace GestaoAtivosTI
{
    partial class FormPrincipal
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
            dgvEquipamentos = new DataGridView();
            btnNovo = new Button();
            btnRemover = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEquipamentos).BeginInit();
            SuspendLayout();
            // 
            // dgvEquipamentos
            // 
            dgvEquipamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipamentos.Location = new Point(54, 51);
            dgvEquipamentos.Name = "dgvEquipamentos";
            dgvEquipamentos.RowHeadersWidth = 51;
            dgvEquipamentos.Size = new Size(300, 188);
            dgvEquipamentos.TabIndex = 0;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(46, 268);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(209, 29);
            btnNovo.TabIndex = 1;
            btnNovo.Text = "Novo Equipamento";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnRemover
            // 
            btnRemover.Location = new Point(56, 329);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(209, 29);
            btnRemover.TabIndex = 2;
            btnRemover.Text = "Dar Baixa (Remover)";
            btnRemover.UseVisualStyleBackColor = true;
            btnRemover.Click += btnRemover_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRemover);
            Controls.Add(btnNovo);
            Controls.Add(dgvEquipamentos);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            ((System.ComponentModel.ISupportInitialize)dgvEquipamentos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvEquipamentos;
        private Button btnNovo;
        private Button btnRemover;
    }
}