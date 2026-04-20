Imports System
Imports System.Windows.Forms
Friend Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New Form03_TabAndSplit())
    End Sub
End Module
