namespace Flyweight
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnCloud1 = new System.Windows.Forms.Button();
            this.btnCloud2 = new System.Windows.Forms.Button();
            this.btnCloud3 = new System.Windows.Forms.Button();
            this.tmrMove = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // btnCloud1
            // 
            this.btnCloud1.Location = new System.Drawing.Point(12, 22);
            this.btnCloud1.Name = "btnCloud1";
            this.btnCloud1.Size = new System.Drawing.Size(75, 35);
            this.btnCloud1.TabIndex = 0;
            this.btnCloud1.Text = "Add Cloud 1";
            this.btnCloud1.UseVisualStyleBackColor = true;
            this.btnCloud1.Click += new System.EventHandler(this.btnCloud1_Click);
            // 
            // btnCloud2
            // 
            this.btnCloud2.Location = new System.Drawing.Point(93, 22);
            this.btnCloud2.Name = "btnCloud2";
            this.btnCloud2.Size = new System.Drawing.Size(75, 35);
            this.btnCloud2.TabIndex = 1;
            this.btnCloud2.Text = "Add Cloud 2";
            this.btnCloud2.UseVisualStyleBackColor = true;
            this.btnCloud2.Click += new System.EventHandler(this.btnCloud2_Click);
            // 
            // btnCloud3
            // 
            this.btnCloud3.Location = new System.Drawing.Point(174, 22);
            this.btnCloud3.Name = "btnCloud3";
            this.btnCloud3.Size = new System.Drawing.Size(75, 35);
            this.btnCloud3.TabIndex = 2;
            this.btnCloud3.Text = "Add Cloud 3";
            this.btnCloud3.UseVisualStyleBackColor = true;
            this.btnCloud3.Click += new System.EventHandler(this.btnCloud3_Click);
            // 
            // tmrMove
            // 
            this.tmrMove.Interval = 50;
            this.tmrMove.Tick += new System.EventHandler(this.tmrMove_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCloud3);
            this.Controls.Add(this.btnCloud2);
            this.Controls.Add(this.btnCloud1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCloud1;
        private System.Windows.Forms.Button btnCloud2;
        private System.Windows.Forms.Button btnCloud3;
        private System.Windows.Forms.Timer tmrMove;
    }
}

