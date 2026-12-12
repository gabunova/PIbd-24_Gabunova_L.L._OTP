namespace ProjectFuelAccounting.Forms;

partial class FormDirectoryReport
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        checkBoxDrivers = new CheckBox();
        checkBoxCars = new CheckBox();
        checkBoxRoutes = new CheckBox();
        buttonBuild = new Button();
        SuspendLayout();

        checkBoxDrivers.AutoSize = true;
        checkBoxDrivers.Location = new Point(28, 28);
        checkBoxDrivers.Name = "checkBoxDrivers";
        checkBoxDrivers.Size = new Size(78, 19);
        checkBoxDrivers.TabIndex = 0;
        checkBoxDrivers.Text = "Водители";
        checkBoxDrivers.UseVisualStyleBackColor = true;

        checkBoxCars.AutoSize = true;
        checkBoxCars.Location = new Point(28, 66);
        checkBoxCars.Name = "checkBoxCars";
        checkBoxCars.Size = new Size(92, 19);
        checkBoxCars.TabIndex = 1;
        checkBoxCars.Text = "Автомобили";
        checkBoxCars.UseVisualStyleBackColor = true;

        checkBoxRoutes.AutoSize = true;
        checkBoxRoutes.Location = new Point(28, 104);
        checkBoxRoutes.Name = "checkBoxRoutes";
        checkBoxRoutes.Size = new Size(83, 19);
        checkBoxRoutes.TabIndex = 2;
        checkBoxRoutes.Text = "Маршруты";
        checkBoxRoutes.UseVisualStyleBackColor = true;

        buttonBuild.Location = new Point(185, 58);
        buttonBuild.Name = "buttonBuild";
        buttonBuild.Size = new Size(125, 34);
        buttonBuild.TabIndex = 3;
        buttonBuild.Text = "Сформировать";
        buttonBuild.UseVisualStyleBackColor = true;
        buttonBuild.Click += ButtonBuild_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(340, 155);
        Controls.Add(buttonBuild);
        Controls.Add(checkBoxRoutes);
        Controls.Add(checkBoxCars);
        Controls.Add(checkBoxDrivers);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "FormDirectoryReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Документ со справочниками";
        ResumeLayout(false);
        PerformLayout();
    }

    private CheckBox checkBoxDrivers = null!;
    private CheckBox checkBoxCars = null!;
    private CheckBox checkBoxRoutes = null!;
    private Button buttonBuild = null!;
}