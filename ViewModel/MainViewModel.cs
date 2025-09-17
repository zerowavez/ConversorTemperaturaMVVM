using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace ConversorTemperaturaMVVM.ViewModel
{
    public partial class MainViewModel : INotifyPropertyChanged
    {
        //essa variável contém o valor real da temperatura
        private double _tempInput;
        //essa é a variável pública pela qual podemos acessar o valor da variável acima
        public double TempInput
        {
            //o get abaixo retorna o valor armazenado na variável _tempInput
            get => _tempInput;
            //o set abaixo primeiro roda um check para saber se o valor na variável _tempInput é igual ao valor inserido pelo usuário
            //caso ele não seja, passamos o valor inserido para a variável _tempInput
            set
            {
                if (_tempInput != value)
                {
                    _tempInput = value;
                    //o comando abaixo notifica a interface de que o valor da temperatura foi alterado
                    OnPropertyChanged();
                    //o comando abaixo faz a conversão do valor em celsius para farenheit
                    ConvertToFarenheit();
                }
            } //esse processo se chama encapsulamento
        }
        
        //aqui acontece a mesma coisa mas com o valor pós conversão
        private double _tempOutput;
        public double TempOutput
        {
            get => _tempOutput;
            set
            {
                if (_tempOutput != value)
                {
                    _tempOutput = value;
                    OnPropertyChanged();
                }
            }
        }

        //esse evento notifica o sistema de bindings caso haja alguma alteração em alguma propriedade
        public event PropertyChangedEventHandler PropertyChanged;

        //esse é um método protegido feito para ser usado dentro desta classe ou outras classes que a implementam
        //o propertyName é um argumento opcional que automaticamente recebe o nome da propriedade que o convoca (caso nenhum atributo seja passado) 
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            //esse comando checa se há alguma instância que faz uso do evento PropertyChanged
            //caso sim, ele ativa o evento junto da instância atual e um novo objeto PropertyChangedEventArgs que contém o nome da propriedade alterada
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void ConvertToFarenheit() 
        {
            TempOutput = (TempInput * 9 / 5) + 32;
        }
    }
}
