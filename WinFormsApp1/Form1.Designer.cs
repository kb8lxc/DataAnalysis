namespace WinFormsApp1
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
      pictureBox1 = new PictureBox();
      label1 = new Label();
      label2 = new Label();
      txtPlateData = new TextBox();
      txtScanId = new TextBox();
      ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
      SuspendLayout();
      // 
      // pictureBox1
      // 
      pictureBox1.Location = new Point(2, 2);
      pictureBox1.Name = "pictureBox1";
      pictureBox1.Size = new Size(456, 442);
      pictureBox1.TabIndex = 0;
      pictureBox1.TabStop = false;
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Location = new Point(488, 25);
      label1.Name = "label1";
      label1.Size = new Size(63, 15);
      label1.TabIndex = 1;
      label1.Text = "Plate Data:";
      // 
      // label2
      // 
      label2.AutoSize = true;
      label2.Location = new Point(488, 64);
      label2.Name = "label2";
      label2.Size = new Size(49, 15);
      label2.TabIndex = 2;
      label2.Text = "Scan ID:";
      // 
      // txtPlateData
      // 
      txtPlateData.Location = new Point(557, 22);
      txtPlateData.Name = "txtPlateData";
      txtPlateData.ReadOnly = true;
      txtPlateData.Size = new Size(100, 23);
      txtPlateData.TabIndex = 3;
      // 
      // txtScanId
      // 
      txtScanId.Location = new Point(557, 64);
      txtScanId.Name = "txtScanId";
      txtScanId.ReadOnly = true;
      txtScanId.Size = new Size(220, 23);
      txtScanId.TabIndex = 4;
      // 
      // Form1
      // 
      AutoScaleDimensions = new SizeF(7F, 15F);
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size(800, 450);
      Controls.Add(txtScanId);
      Controls.Add(txtPlateData);
      Controls.Add(label2);
      Controls.Add(label1);
      Controls.Add(pictureBox1);
      Name = "Form1";
      Text = "Form1";
      ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
      ResumeLayout(false);
      PerformLayout();
    }

    #endregion

    private PictureBox pictureBox1;
    private Label label1;
    private Label label2;
    private TextBox txtPlateData;
    private TextBox txtScanId;
  }
}
