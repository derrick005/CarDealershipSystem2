Imports Microsoft.Data.SqlClient
Imports dotenv.net

Namespace Data
    Public Module DatabaseHelper
        Public Function GetConnectionString() As String
            dotenv.net.DotEnv.Load()

            Dim dbServer As String = Environment.GetEnvironmentVariable("DB_SERVER")
            Dim dbName As String = Environment.GetEnvironmentVariable("DB_NAME")

            If String.IsNullOrWhiteSpace(dbServer) OrElse String.IsNullOrWhiteSpace(dbName) Then
                Throw New Exception("Database settings are missing. Check your .env file.")
            End If

            Return $"Data Source={dbServer};Initial Catalog={dbName};Integrated Security=True;TrustServerCertificate=True;Connect Timeout=15;"
        End Function

        Public Function GetConnection() As SqlConnection
            Return New SqlConnection(GetConnectionString())
        End Function
    End Module
End Namespace