using eSports.Models;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace eSports.Services
{
    public static class XmlService
    {
        #region Ler

        public static Dados Load(string path)
        {
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Prohibit;

            XDocument document;

            try
            {
                using (XmlReader reader = XmlReader.Create(path, settings))
                {
                    document = XDocument.Load(reader, LoadOptions.SetLineInfo);
                }
            }
            catch (XmlException ex)
            {
                throw new InvalidDataException("O ficheiro XML está mal formado (linha " + ex.LineNumber + ").");
            }

            XElement root = document.Root;

            if (root.Name.LocalName != "Campeonatos")
                throw new InvalidDataException("O ficheiro XML não tem o elemento Campeonatos.");

            Dados data = new Dados();

            foreach (XElement item in root.Elements("Campeonato"))
                data.Campeonatos.Add(ReadChampionship(item));

            return data;
        }

        private static Campeonato ReadChampionship(XElement element)
        {
            Campeonato championship = new Campeonato();
            championship.Id = ReadInt(Child(element, "Id"));
            championship.Nome = Child(element, "Nome").Value;
            championship.Ano = ReadInt(Child(element, "Ano"));

            foreach (XElement item in element.Elements("Torneios").Elements("Torneio"))
                championship.Torneios.Add(ReadTournament(item));

            return championship;
        }

        private static Torneio ReadTournament(XElement element)
        {
            Torneio tournament = new Torneio();
            tournament.Id = ReadInt(Child(element, "Id"));
            tournament.Nome = Child(element, "Nome").Value;
            tournament.Jogo = Child(element, "Jogo").Value;

            foreach (XElement item in element.Elements("Equipas").Elements("Equipa"))
                tournament.Equipas.Add(ReadTeam(item));

            foreach (XElement item in element.Elements("Partidas").Elements("Partida"))
                tournament.Partidas.Add(ReadMatch(item));

            return tournament;
        }

        private static Equipa ReadTeam(XElement element)
        {
            Equipa team = new Equipa();
            team.Id = ReadInt(Child(element, "Id"));
            team.Nome = Child(element, "Nome").Value;
            team.Pais = (string)element.Element("Pais") ?? "";

            foreach (XElement item in element.Elements("Jogadores").Elements("Jogador"))
                team.Jogadores.Add(ReadPlayer(item));

            return team;
        }

        private static Jogador ReadPlayer(XElement element)
        {
            Jogador player = new Jogador();
            player.Id = ReadInt(Child(element, "Id"));
            player.Nome = Child(element, "Nome").Value;
            player.Nickname = Child(element, "Nickname").Value;
            player.Idade = ReadInt(Child(element, "Idade"));

            foreach (XElement item in element.Elements("Pontuacoes").Elements("Ponto"))
                player.Pontuacoes.Add(ReadInt(item));

            return player;
        }

        private static Partida ReadMatch(XElement element)
        {
            Partida match = new Partida();
            match.Id = ReadInt(Child(element, "Id"));
            match.Data = ReadDate(Child(element, "Data"));
            match.IdEquipaA = ReadInt(Child(element, "IdEquipaA"));
            match.IdEquipaB = ReadInt(Child(element, "IdEquipaB"));
            match.ResultadoA = ReadResult(element.Element("ResultadoA"));
            match.ResultadoB = ReadResult(element.Element("ResultadoB"));

            return match;
        }

        // sem elemento (ou vazio) = partida ainda por jogar
        private static int? ReadResult(XElement element)
        {
            if (element == null || element.Value.Trim() == "")
                return null;

            return ReadInt(element);
        }

        private static int ReadInt(XElement element)
        {
            int number;

            if (int.TryParse(element.Value, out number))
                return number;

            throw new InvalidDataException(Line(element) + "o elemento " + element.Name.LocalName + " tem de ser um número inteiro.");
        }

        private static DateTime ReadDate(XElement element)
        {
            DateTime date;

            if (DateTime.TryParse(element.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                return date;

            throw new InvalidDataException(Line(element) + "a data está mal escrita.");
        }

        private static XElement Child(XElement parent, string name)
        {
            XElement element = parent.Element(name);

            if (element == null)
                throw new InvalidDataException(Line(parent) + "falta o elemento " + name + " em " + parent.Name.LocalName + ".");

            return element;
        }

        private static string Line(XElement element)
        {
            IXmlLineInfo info = element;
            return "Linha " + info.LineNumber + ": ";
        }

        #endregion

        #region Gravar

        public static void Save(Dados data, string path)
        {
            XDocument document = new XDocument(
                new XElement("Campeonatos",
                    data.Campeonatos.Select(c => WriteChampionship(c))));

            document.Save(path);
        }

        private static XElement WriteChampionship(Campeonato championship)
        {
            return new XElement("Campeonato",
                new XElement("Id", championship.Id),
                new XElement("Nome", championship.Nome),
                new XElement("Ano", championship.Ano),
                new XElement("Torneios", championship.Torneios.Select(t => WriteTournament(t))));
        }

        private static XElement WriteTournament(Torneio tournament)
        {
            return new XElement("Torneio",
                new XElement("Id", tournament.Id),
                new XElement("Nome", tournament.Nome),
                new XElement("Jogo", tournament.Jogo),
                new XElement("Equipas", tournament.Equipas.Select(e => WriteTeam(e))),
                new XElement("Partidas", tournament.Partidas.Select(p => WriteMatch(p))));
        }

        private static XElement WriteTeam(Equipa team)
        {
            return new XElement("Equipa",
                new XElement("Id", team.Id),
                new XElement("Nome", team.Nome),
                new XElement("Pais", team.Pais),
                new XElement("Jogadores", team.Jogadores.Select(j => WritePlayer(j))));
        }

        private static XElement WritePlayer(Jogador player)
        {
            return new XElement("Jogador",
                new XElement("Id", player.Id),
                new XElement("Nome", player.Nome),
                new XElement("Nickname", player.Nickname),
                new XElement("Idade", player.Idade),
                new XElement("Pontuacoes", player.Pontuacoes.Select(s => new XElement("Ponto", s))));
        }

        private static XElement WriteMatch(Partida match)
        {
            XElement element = new XElement("Partida",
                new XElement("Id", match.Id),
                new XElement("Data", match.Data),
                new XElement("IdEquipaA", match.IdEquipaA),
                new XElement("IdEquipaB", match.IdEquipaB));

            if (match.ResultadoA != null)
                element.Add(new XElement("ResultadoA", match.ResultadoA));

            if (match.ResultadoB != null)
                element.Add(new XElement("ResultadoB", match.ResultadoB));

            return element;
        }

        #endregion
    }
}