Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication
        Private Sub MyApplication_UnhandledException(sender As Object, e As UnhandledExceptionEventArgs) Handles Me.UnhandledException
            Try
                Dim msg As String = If(e.Exception IsNot Nothing, e.Exception.Message, "An unexpected error occurred.")
                System.Diagnostics.Debug.WriteLine("GLOBAL UNHANDLED EXCEPTION: " & If(e.Exception IsNot Nothing, e.Exception.ToString(), msg))
                MessageBox.Show(
                    "An unexpected error occurred, but the system has safely recovered:" & vbCrLf & vbCrLf &
                    msg & vbCrLf & vbCrLf &
                    "If this continues, please contact the IT Administrator.",
                    "Barangay Maly System — Recovered Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
                e.ExitApplication = False
            Catch
            End Try
        End Sub
    End Class
End Namespace
