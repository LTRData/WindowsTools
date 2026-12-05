<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AboutBox
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Friend WithEvents TableLayoutPanel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents LogoPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents LabelProductName As System.Windows.Forms.Label
    Friend WithEvents LabelVersion As System.Windows.Forms.Label
    Friend WithEvents LabelCompanyName As System.Windows.Forms.Label
    Friend WithEvents TextBoxDescription As System.Windows.Forms.TextBox
    Friend WithEvents OKButton As System.Windows.Forms.Button
    Friend WithEvents LabelCopyright As System.Windows.Forms.Label

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AboutBox))
        TableLayoutPanel = New System.Windows.Forms.TableLayoutPanel()
        LogoPictureBox = New System.Windows.Forms.PictureBox()
        LabelProductName = New System.Windows.Forms.Label()
        LabelVersion = New System.Windows.Forms.Label()
        LabelCopyright = New System.Windows.Forms.Label()
        LabelCompanyName = New System.Windows.Forms.Label()
        TextBoxDescription = New System.Windows.Forms.TextBox()
        OKButton = New System.Windows.Forms.Button()
        LinkLabel = New System.Windows.Forms.LinkLabel()
        TableLayoutPanel.SuspendLayout()
        CType(LogoPictureBox, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel
        ' 
        TableLayoutPanel.ColumnCount = 2
        TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F))
        TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67F))
        TableLayoutPanel.Controls.Add(LogoPictureBox, 0, 0)
        TableLayoutPanel.Controls.Add(LabelProductName, 1, 0)
        TableLayoutPanel.Controls.Add(LabelVersion, 1, 1)
        TableLayoutPanel.Controls.Add(LabelCopyright, 1, 2)
        TableLayoutPanel.Controls.Add(LabelCompanyName, 1, 3)
        TableLayoutPanel.Controls.Add(TextBoxDescription, 1, 4)
        TableLayoutPanel.Controls.Add(OKButton, 1, 6)
        TableLayoutPanel.Controls.Add(LinkLabel, 1, 5)
        TableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill
        TableLayoutPanel.Location = New System.Drawing.Point(10, 10)
        TableLayoutPanel.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        TableLayoutPanel.Name = "TableLayoutPanel"
        TableLayoutPanel.RowCount = 7
        TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F))
        TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F))
        TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F))
        TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F))
        TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F))
        TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F))
        TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F))
        TableLayoutPanel.Size = New System.Drawing.Size(463, 298)
        TableLayoutPanel.TabIndex = 0
        ' 
        ' LogoPictureBox
        ' 
        LogoPictureBox.Dock = System.Windows.Forms.DockStyle.Fill
        LogoPictureBox.Image = CType(resources.GetObject("LogoPictureBox.Image"), Drawing.Image)
        LogoPictureBox.Location = New System.Drawing.Point(4, 3)
        LogoPictureBox.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        LogoPictureBox.Name = "LogoPictureBox"
        TableLayoutPanel.SetRowSpan(LogoPictureBox, 7)
        LogoPictureBox.Size = New System.Drawing.Size(144, 292)
        LogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        LogoPictureBox.TabIndex = 0
        LogoPictureBox.TabStop = False
        ' 
        ' LabelProductName
        ' 
        LabelProductName.Dock = System.Windows.Forms.DockStyle.Fill
        LabelProductName.Location = New System.Drawing.Point(159, 0)
        LabelProductName.Margin = New System.Windows.Forms.Padding(7, 0, 4, 0)
        LabelProductName.MaximumSize = New System.Drawing.Size(0, 20)
        LabelProductName.Name = "LabelProductName"
        LabelProductName.Size = New System.Drawing.Size(300, 20)
        LabelProductName.TabIndex = 0
        LabelProductName.Text = "Product Name"
        LabelProductName.TextAlign = Drawing.ContentAlignment.MiddleLeft
        ' 
        ' LabelVersion
        ' 
        LabelVersion.Dock = System.Windows.Forms.DockStyle.Fill
        LabelVersion.Location = New System.Drawing.Point(159, 27)
        LabelVersion.Margin = New System.Windows.Forms.Padding(7, 0, 4, 0)
        LabelVersion.MaximumSize = New System.Drawing.Size(0, 20)
        LabelVersion.Name = "LabelVersion"
        LabelVersion.Size = New System.Drawing.Size(300, 20)
        LabelVersion.TabIndex = 0
        LabelVersion.Text = "Version"
        LabelVersion.TextAlign = Drawing.ContentAlignment.MiddleLeft
        ' 
        ' LabelCopyright
        ' 
        LabelCopyright.Dock = System.Windows.Forms.DockStyle.Fill
        LabelCopyright.Location = New System.Drawing.Point(159, 54)
        LabelCopyright.Margin = New System.Windows.Forms.Padding(7, 0, 4, 0)
        LabelCopyright.MaximumSize = New System.Drawing.Size(0, 20)
        LabelCopyright.Name = "LabelCopyright"
        LabelCopyright.Size = New System.Drawing.Size(300, 20)
        LabelCopyright.TabIndex = 0
        LabelCopyright.Text = "Copyright"
        LabelCopyright.TextAlign = Drawing.ContentAlignment.MiddleLeft
        ' 
        ' LabelCompanyName
        ' 
        LabelCompanyName.Dock = System.Windows.Forms.DockStyle.Fill
        LabelCompanyName.Location = New System.Drawing.Point(159, 81)
        LabelCompanyName.Margin = New System.Windows.Forms.Padding(7, 0, 4, 0)
        LabelCompanyName.MaximumSize = New System.Drawing.Size(0, 20)
        LabelCompanyName.Name = "LabelCompanyName"
        LabelCompanyName.Size = New System.Drawing.Size(300, 20)
        LabelCompanyName.TabIndex = 0
        LabelCompanyName.Text = "Company Name"
        LabelCompanyName.TextAlign = Drawing.ContentAlignment.MiddleLeft
        ' 
        ' TextBoxDescription
        ' 
        TextBoxDescription.Dock = System.Windows.Forms.DockStyle.Fill
        TextBoxDescription.Location = New System.Drawing.Point(159, 111)
        TextBoxDescription.Margin = New System.Windows.Forms.Padding(7, 3, 4, 3)
        TextBoxDescription.Multiline = True
        TextBoxDescription.Name = "TextBoxDescription"
        TextBoxDescription.ReadOnly = True
        TextBoxDescription.ScrollBars = System.Windows.Forms.ScrollBars.Both
        TextBoxDescription.Size = New System.Drawing.Size(300, 131)
        TextBoxDescription.TabIndex = 0
        TextBoxDescription.TabStop = False
        TextBoxDescription.Text = resources.GetString("TextBoxDescription.Text")
        ' 
        ' OKButton
        ' 
        OKButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right
        OKButton.DialogResult = System.Windows.Forms.DialogResult.OK
        OKButton.Location = New System.Drawing.Point(371, 271)
        OKButton.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        OKButton.Name = "OKButton"
        OKButton.Size = New System.Drawing.Size(88, 24)
        OKButton.TabIndex = 0
        OKButton.Text = "OK"
        ' 
        ' LinkLabel
        ' 
        LinkLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        LinkLabel.AutoSize = True
        LinkLabel.Location = New System.Drawing.Point(156, 249)
        LinkLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        LinkLabel.Name = "LinkLabel"
        LinkLabel.Size = New System.Drawing.Size(125, 15)
        LinkLabel.TabIndex = 1
        LinkLabel.TabStop = True
        LinkLabel.Text = "http://www.ltr-data.se"
        ' 
        ' AboutBox
        ' 
        AcceptButton = OKButton
        AutoScaleDimensions = New System.Drawing.SizeF(7F, 15F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = OKButton
        ClientSize = New System.Drawing.Size(483, 318)
        Controls.Add(TableLayoutPanel)
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "AboutBox"
        Padding = New System.Windows.Forms.Padding(10, 10, 10, 10)
        ShowInTaskbar = False
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Text = "About"
        TableLayoutPanel.ResumeLayout(False)
        TableLayoutPanel.PerformLayout()
        CType(LogoPictureBox, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub
    Friend WithEvents LinkLabel As System.Windows.Forms.LinkLabel

End Class
