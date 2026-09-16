using System;
using System.Collections.Generic;

namespace CheckBoxEx;

public partial class MainPage : ContentPage
{
    private readonly List<CheckBox> checkboxes = new();

    public MainPage()
    {
        InitializeComponent();
        AtualizarContador();
    }

    private void Adicionar_Clicked(object sender, EventArgs e)
    {
        string tarefa = TarefaEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(tarefa))
        {
            return;
        }

        CheckBox checkBox = new CheckBox
        {
            VerticalOptions = LayoutOptions.Center
        };

        Label label = new Label
        {
            Text = tarefa,
            FontSize = 17,
            VerticalOptions = LayoutOptions.Center,
            TextColor = Colors.Black
        };

        checkBox.CheckedChanged += (s, args) =>
        {
            if (args.Value)
            {
                label.TextDecorations = TextDecorations.Strikethrough;
                label.TextColor = Colors.Gray;
            }
            else
            {
                label.TextDecorations = TextDecorations.None;
                label.TextColor = Colors.Black;
            }

            AtualizarContador();
        };

        HorizontalStackLayout linha = new HorizontalStackLayout
        {
            Spacing = 8,
            Padding = new Thickness(5, 2)
        };

        linha.Children.Add(checkBox);
        linha.Children.Add(label);

        ListaTarefas.Children.Add(linha);

        checkboxes.Add(checkBox);

        TarefaEntry.Text = string.Empty;

        AtualizarContador();
    }

    private void AtualizarContador()
    {
        int total = checkboxes.Count;
        int concluidas = 0;

        foreach (CheckBox checkBox in checkboxes)
        {
            if (checkBox.IsChecked)
            {
                concluidas++;
            }
        }

        ContadorLabel.Text = $"{concluidas} de {total} tarefas concluídas";
    }
}