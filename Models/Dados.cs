using eSports.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace eSports.Models
{
    public class Dados
    {
        public List<Campeonato> Campeonatos { get; set; } = new List<Campeonato>();
    }
}