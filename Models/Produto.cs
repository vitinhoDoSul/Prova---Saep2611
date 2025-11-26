using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ProvaSaep27.Models
{
    public class Produto
    {
       public int Id { get; set; }
    public int Estoque { get; set; }
    public string MaterialNome { get; set; }
    public string Textura { get; set; }
    public DateTime Validade { get; set; }
    public string Cor { get; set; }
    public double Peso { get; set; }
    public decimal Preco { get; set; }
    }
}