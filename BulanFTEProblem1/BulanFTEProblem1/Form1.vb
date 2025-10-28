Public Class Form1
    Class Artwork
        Public Title As String
        Public Artist As String
        Public Price As Integer
        Public Category As String
    End Class

    Dim artworks As New List(Of Artwork)

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAddArtwork.Click
        Try
            If txtTitle.Text = "" Or txtArtist.Text = "" Or cboCategory.Text = "" Then
                MsgBox("Please fill all fields.") : Exit Sub
            End If
            Dim price As Integer
            If Not Integer.TryParse(txtPrice.Text, price) Then MsgBox("Invalid price.") : Exit Sub

            Dim a As New Artwork With {.Title = txtTitle.Text, .Artist = txtArtist.Text,
                                       .Price = price, .Category = cboCategory.Text}
            artworks.Add(a)
            ListBox1.Items.Add($"{a.Title} by {a.Artist} - {a.Category} - PHP {a.Price}")
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyzeExhibit.Click
        If artworks.Count = 0 Then
            MsgBox("No artworks.")
            Exit Sub
        End If

        Dim totalPrice = artworks.Sum(Function(a) a.Price)
        Dim avgPrice = totalPrice / artworks.Count
        Dim maxPrice = artworks.Max(Function(a) a.Price)
        Dim minPrice = artworks.Min(Function(a) a.Price)

        Dim highest = artworks.First(Function(a) a.Price = maxPrice)
        Dim lowest = artworks.First(Function(a) a.Price = minPrice)

        Dim categories() As String = {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"}

        Dim breakdown As String = ""
            For Each cat In categories
                Dim count = artworks.Where(Function(a) a.Category IsNot Nothing AndAlso a.Category.ToLower() = cat.ToLower()).Count()
                breakdown &= $"{cat}: {count}" & vbCrLf
            Next

        MsgBox(
        $"Total Artworks: {artworks.Count}" & vbCrLf &
        $"Average Price: PHP {avgPrice:F2}" & vbCrLf &
        $"Highest Priced Artwork: {highest.Title} by {highest.Artist}" & vbCrLf &
        $"Lowest Priced Artwork: {lowest.Title} by {lowest.Artist}" & vbCrLf &
        "Category Breakdown:" & vbCrLf & breakdown,
        MsgBoxStyle.Information,
        "ANALYSIS OF EXHIBIT"
    )
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        If ListBox1.SelectedIndex = -1 Then
            MsgBox("Select Artwork.")
            Exit Sub
        End If

        Dim index As Integer = ListBox1.SelectedIndex
        artworks.RemoveAt(index)
        ListBox1.Items.RemoveAt(index)

        MsgBox("Artwork Removed.")
    End Sub
End Class
