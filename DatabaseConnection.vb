
Imports MySql.Data.MySqlClient

Module DatabaseConnection

    Public Function TestConnection(ByRef errorMessage As String) As Boolean

        errorMessage = ""

        Dim connectionString As String =
            "server=localhost;" &
            "port=3306;" &
            "database=grp4_banking_db;" &
            "user id=grp4_app;" &
            "password=" & Environment.GetEnvironmentVariable("GRP4_DB_PASSWORD") & ";"


        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Return True
            End Using

        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try

    End Function

End Module
