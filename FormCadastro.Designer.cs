namespace GestaoAtivosTI
{
    partial class FormCadastro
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
            cmbTipoEquipamento = new ComboBox();
            txtNumeroSerie = new TextBox();
            txtMarca = new TextBox();
            txtValorArquisicao = new TextBox();
            txtEspecifico = new TextBox();
            label1 = new Label();
            label2 = new Label();
            imageList1 = new ImageList(components);
            label3 = new Label();
            lblEspecifico = new Label();
            btnSalvar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // cmbTipoEquipamento
            // 
            cmbTipoEquipamento.FormattingEnabled = true;
            cmbTipoEquipamento.Location = new Point(28, 28);
            cmbTipoEquipamento.Name = "cmbTipoEquipamento";
            cmbTipoEquipamento.Size = new Size(151, 28);
            cmbTipoEquipamento.TabIndex = 0;
            // 
            // txtNumeroSerie
            // 
            txtNumeroSerie.Location = new Point(33, 110);
            txtNumeroSerie.Name = "txtNumeroSerie";
            txtNumeroSerie.Size = new Size(125, 27);
            txtNumeroSerie.TabIndex = 1;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(84, 114);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(125, 27);
            txtMarca.TabIndex = 2;
            // 
            // txtValorArquisicao
            // 
            txtValorArquisicao.Location = new Point(116, 120);
            txtValorArquisicao.Name = "txtValorArquisicao";
            txtValorArquisicao.Size = new Size(125, 27);
            txtValorArquisicao.TabIndex = 3;
            // 
            // txtEspecifico
            // 
            txtEspecifico.Location = new Point(157, 119);
            txtEspecifico.Name = "txtEspecifico";
            txtEspecifico.Size = new Size(125, 27);
            txtEspecifico.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 206);
            label1.Name = "label1";
            label1.Size = new Size(121, 20);
            label1.TabIndex = 5;
            label1.Text = "Número da Serie";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 203);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 6;
            label2.Text = "Marca";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(83, 204);
            label3.Name = "label3";
            label3.Size = new Size(138, 20);
            label3.TabIndex = 7;
            label3.Text = "Valor da Arquisição";
            // 
            // lblEspecifico
            // 
            lblEspecifico.AutoSize = true;
            lblEspecifico.Location = new Point(124, 210);
            lblEspecifico.Name = "lblEspecifico";
            lblEspecifico.Size = new Size(76, 20);
            lblEspecifico.TabIndex = 8;
            lblEspecifico.Text = "Especifico";
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(26, 252);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(94, 29);
            btnSalvar.TabIndex = 9;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(53, 300);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FormCadastro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(lblEspecifico);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEspecifico);
            Controls.Add(txtValorArquisicao);
            Controls.Add(txtMarca);
            Controls.Add(txtNumeroSerie);
            Controls.Add(cmbTipoEquipamento);
            Name = "FormCadastro";
            Text = "FormCadastro";
            Load += FormCadastro_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTipoEquipamento;
        private TextBox txtNumeroSerie;
        private TextBox txtMarca;
        private TextBox txtValorArquisicao;
        private TextBox txtEspecifico;
        private Label label1;
        private Label label2;
        private ImageList imageList1;
        private Label label3;
        private Label lblEspecifico;
        private Button btnSalvar;
        private Button btnCancelar;
    }
}