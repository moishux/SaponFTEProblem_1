Imports System.Linq

Public Class Form1


    Private Class Artwork
        Public Property Title As String
        Public Property Artist As String
        Public Property Category As String
        Public Property Price As Decimal
    End Class


    Private artworks As New List(Of Artwork)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cboCategory.Items.AddRange(New String() {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"})
    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try

            If txtTitle.Text.Trim() = "" Or txtArtist.Text.Trim() = "" Or cboCategory.SelectedIndex = -1 Then
                MessageBox.Show("Please fill out all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim price As Decimal
            If Not Decimal.TryParse(txtPrice.Text, price) Then
                MessageBox.Show("Please enter a valid numeric price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If


            Dim art As New Artwork With {
                .Title = txtTitle.Text,
                .Artist = txtArtist.Text,
                .Category = cboCategory.Text,
                .Price = price
            }

            artworks.Add(art)


            lstArtworks.Items.Add($"{art.Title} - {art.Artist} - {art.Category} - ₱{art.Price:N2}")


            txtTitle.Clear()
            txtArtist.Clear()
            txtPrice.Clear()
            cboCategory.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub


    Private Sub btnAnalyzeExhibit_Click(sender As Object, e As EventArgs) Handles btnAnalyzeExhibit.Click
        If artworks.Count = 0 Then
            MessageBox.Show("No artworks to analyze in the exhibit.")
            Exit Sub
        End If

        ' Compute exhibit analysis
        Dim totalValue = artworks.Sum(Function(a) a.Price)
        Dim artistGroup = artworks.GroupBy(Function(a) a.Artist).OrderByDescending(Function(g) g.Count()).First()
        Dim topArtist = artistGroup.Key
        Dim topArtistCount = artistGroup.Count()

        Dim topCategory = artworks.GroupBy(Function(a) a.Category).
                                   OrderByDescending(Function(g) g.Count()).
                                   First().Key

        ' Build result text
        Dim result As String = "🎨 Exhibit Analysis Report" & vbCrLf &
                               "--------------------------------" & vbCrLf &
                               $"Total Exhibit Value: ₱{totalValue:N2}" & vbCrLf &
                               $"Top Contributing Artist: {topArtist} ({topArtistCount} artworks)" & vbCrLf &
                               $"Most Common Category: {topCategory}" & vbCrLf &
                               $"Total Pieces in Exhibit: {artworks.Count}"

        ' ✅ Display in MessageBox
        MessageBox.Show(result, "Exhibit Analysis", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Also display in txtResult for record
        txtResult.Text = result
    End Sub



    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        artworks.Clear()
        lstArtworks.Items.Clear()
        txtResult.Clear()
        txtTitle.Clear()
        txtArtist.Clear()
        txtPrice.Clear()
        cboCategory.SelectedIndex = -1
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub btnAnalyze_Click_1(sender As Object, e As EventArgs) Handles btnAnalyzeExhibit.Click

    End Sub
End Class
