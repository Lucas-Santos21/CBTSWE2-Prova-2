using System;
using System.Collections.Generic;
using System.Text;

namespace Prova2.Desktop.Models
{
    public class UsuarioViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}