Imports Stripe

Partial Class pago_stripe
    Inherits System.Web.UI.Page
    Public clientSecret As String = ""

    Private Sub pago_stripe_Load(sender As Object, e As EventArgs) Handles Me.Load

        'If Not IsPostBack Then

        '    Dim [options] = New PaymentIntentCreateOptions With {
        '        .Amount = 10000,
        '        .Currency = "mxn",
        '        .PaymentMethodTypes = New List(Of String) From {
        '            "card"
        '        }
        '    }

        '    Dim service = New PaymentIntentService()
        '    Dim paymentIntent = service.Create(options)
        '    clientSecret = paymentIntent.ClientSecret


        'Else

        'End If

    End Sub
End Class
