<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.ClockTimer = New System.Windows.Forms.Timer(Me.components)
        Me.Clocklb = New System.Windows.Forms.Label()
        Me.ChronoLb = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.StartBtn = New System.Windows.Forms.Button()
        Me.StopBtn = New System.Windows.Forms.Button()
        Me.ResetBtn = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Cronomètre = New System.Windows.Forms.GroupBox()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Cronomètre.SuspendLayout()
        Me.SuspendLayout()
        '
        'ClockTimer
        '
        '
        'Clocklb
        '
        Me.Clocklb.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Clocklb.AutoSize = True
        Me.Clocklb.Font = New System.Drawing.Font("3ds", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Clocklb.Location = New System.Drawing.Point(2, 42)
        Me.Clocklb.Name = "Clocklb"
        Me.Clocklb.Size = New System.Drawing.Size(678, 55)
        Me.Clocklb.TabIndex = 0
        Me.Clocklb.Text = "yyyy/MM/dd     HH:mm:ss:fff"
        '
        'ChronoLb
        '
        Me.ChronoLb.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ChronoLb.AutoSize = True
        Me.ChronoLb.Font = New System.Drawing.Font("3ds", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChronoLb.Location = New System.Drawing.Point(10, 15)
        Me.ChronoLb.Name = "ChronoLb"
        Me.ChronoLb.Size = New System.Drawing.Size(324, 55)
        Me.ChronoLb.TabIndex = 1
        Me.ChronoLb.Text = "00:00:00.000"
        '
        'StartBtn
        '
        Me.StartBtn.Location = New System.Drawing.Point(3, 73)
        Me.StartBtn.Name = "StartBtn"
        Me.StartBtn.Size = New System.Drawing.Size(75, 23)
        Me.StartBtn.TabIndex = 2
        Me.StartBtn.Text = "Start"
        Me.StartBtn.UseVisualStyleBackColor = True
        '
        'StopBtn
        '
        Me.StopBtn.Location = New System.Drawing.Point(135, 73)
        Me.StopBtn.Name = "StopBtn"
        Me.StopBtn.Size = New System.Drawing.Size(75, 23)
        Me.StopBtn.TabIndex = 3
        Me.StopBtn.Text = "Stop"
        Me.StopBtn.UseVisualStyleBackColor = True
        '
        'ResetBtn
        '
        Me.ResetBtn.Location = New System.Drawing.Point(264, 73)
        Me.ResetBtn.Name = "ResetBtn"
        Me.ResetBtn.Size = New System.Drawing.Size(75, 23)
        Me.ResetBtn.TabIndex = 4
        Me.ResetBtn.Text = "Reset"
        Me.ResetBtn.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ChronoLb)
        Me.Panel1.Controls.Add(Me.ResetBtn)
        Me.Panel1.Controls.Add(Me.StartBtn)
        Me.Panel1.Controls.Add(Me.StopBtn)
        Me.Panel1.Location = New System.Drawing.Point(6, 19)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(351, 100)
        Me.Panel1.TabIndex = 5
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox1.Controls.Add(Me.Clocklb)
        Me.GroupBox1.Location = New System.Drawing.Point(2, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(681, 142)
        Me.GroupBox1.TabIndex = 6
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Date et heurs"
        '
        'Cronomètre
        '
        Me.Cronomètre.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Cronomètre.Controls.Add(Me.Panel1)
        Me.Cronomètre.Location = New System.Drawing.Point(141, 178)
        Me.Cronomètre.Name = "Cronomètre"
        Me.Cronomètre.Size = New System.Drawing.Size(364, 123)
        Me.Cronomètre.TabIndex = 7
        Me.Cronomètre.TabStop = False
        Me.Cronomètre.Text = "Cronomètre"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(684, 324)
        Me.Controls.Add(Me.Cronomètre)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(700, 363)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Logic clock 3.2.0 (Windows 7)"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Cronomètre.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ClockTimer As Timer
    Friend WithEvents Clocklb As Label
    Friend WithEvents ChronoLb As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents StartBtn As Button
    Friend WithEvents StopBtn As Button
    Friend WithEvents ResetBtn As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Cronomètre As GroupBox
End Class
