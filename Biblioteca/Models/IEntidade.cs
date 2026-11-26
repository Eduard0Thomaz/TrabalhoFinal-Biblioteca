using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca.Models;

// Toda tabela tem um Id. Isso permite ao DAO saber se o registro é novo.
public interface IEntidade
{
    int Id { get; set; }
}
