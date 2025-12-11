using System;
using System.Collections.Generic;


public class Film
{
	public string Tytul { get; private set; }
	public decimal Cena { get; private set; }
	public SalaKina Sala { get; private set; }

	public Film(string tytul, decimal cena, SalaKina sala)
	{
		Tytul = tytul;
		Cena = cena;
		Sala = sala;
	}
}


public abstract class Bilet
{
	public Film Film { get; protected set; }
	public int Miejsce { get; protected set; }

	public Bilet(Film film, int miejsce)
	{
		Film = film;
		Miejsce = miejsce;
	}

	public abstract decimal CenaKoncowa();
}


public class BiletNormalny : Bilet
{
	public BiletNormalny(Film film, int miejsce) : base(film, miejsce) { }

	public override decimal CenaKoncowa()
	{
		return Film.Cena;
	}
}


public class BiletUlgowy : Bilet
{
	public BiletUlgowy(Film film, int miejsce) : base(film, miejsce) { }

	public override decimal CenaKoncowa()
	{
		return Film.Cena * 0.7m;
	}
}


public class SalaKina
{
	public List<int> DostepneMiejsca { get; private set; }

	public SalaKina()
	{
		DostepneMiejsca = new List<int>();
		for (int i = 1; i <= 10; i++)
			DostepneMiejsca.Add(i);
	}

	public bool Rezerwuj(int miejsce)
	{
		return DostepneMiejsca.Remove(miejsce);
	}
}


public class SystemRezerwacji
{
	private List<Film> filmy;
	public List<Bilet> KupioneBilety { get; private set; }

	public SystemRezerwacji()
	{
		KupioneBilety = new List<Bilet>();

		
		filmy = new List<Film>()
		{
			new Film("Superman", 25.0m, new SalaKina()),
			new Film("The Fantastic Four", 20.0m, new SalaKina()),
			new Film("Chainsaw Man – The Movie: Reze Arc", 18.0m, new SalaKina())
		};
	}

	public void Start()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine("===== SYSTEM REZERWACJI BILETÓW =====");
			Console.WriteLine("1. Kup bilet");
			Console.WriteLine("2. Pokaż kupione bilety");
			Console.WriteLine("3. Wyjście");
			Console.Write("Wybierz opcję: ");

			string wybor = Console.ReadLine();

			switch (wybor)
			{
				case "1":
					KupBilet();
					break;
				case "2":
					PokazBilety();
					break;
				case "3":
					return;
				default:
					Console.WriteLine("Nieprawidłowa opcja.");
					Console.ReadKey();
					break;
			}
		}
	}

	private void KupBilet()
	{
		Console.Clear();
		Console.WriteLine("===== WYBÓR FILMU =====");

		for (int i = 0; i < filmy.Count; i++)
		{
			Console.WriteLine($"{i + 1}. {filmy[i].Tytul} - {filmy[i].Cena} zł");
		}

		Console.Write("Wybierz film: ");
		if (!int.TryParse(Console.ReadLine(), out int numerFilmu) ||
			numerFilmu < 1 || numerFilmu > filmy.Count)
		{
			Console.WriteLine("Nie ma takiego filmu.");
			Console.ReadKey();
			return;
		}

		Film wybranyFilm = filmy[numerFilmu - 1];

		Console.Clear();
		Console.WriteLine($"===== MIEJSCA NA FILM: {wybranyFilm.Tytul} =====");
		Console.WriteLine("Dostępne miejsca:");

		foreach (int m in wybranyFilm.Sala.DostepneMiejsca)
			Console.Write(m + " ");

		Console.Write("\nWybierz miejsce: ");
		if (!int.TryParse(Console.ReadLine(), out int miejsce))
		{
			Console.WriteLine("Nieprawidłowy numer miejsca.");
			Console.ReadKey();
			return;
		}

		if (!wybranyFilm.Sala.Rezerwuj(miejsce))
		{
			Console.WriteLine("To miejsce jest już zajęte!");
			Console.ReadKey();
			return;
		}

		Console.WriteLine("1. Bilet normalny");
		Console.WriteLine("2. Bilet ulgowy");
		Console.Write("Wybierz rodzaj biletu: ");

		string rodzaj = Console.ReadLine();
		Bilet bilet;

		if (rodzaj == "1")
			bilet = new BiletNormalny(wybranyFilm, miejsce);
		else if (rodzaj == "2")
			bilet = new BiletUlgowy(wybranyFilm, miejsce);
		else
		{
			Console.WriteLine("Nie ma takiego biletu.");
			Console.ReadKey();
			return;
		}

		KupioneBilety.Add(bilet);

		Console.WriteLine($"Kupiono bilet na film '{wybranyFilm.Tytul}' miejsce {miejsce}.");
		Console.WriteLine($"Cena: {bilet.CenaKoncowa()} zł");
		Console.ReadKey();
	}

	private void PokazBilety()
	{
		Console.Clear();
		Console.WriteLine("===== TWOJE BILETY =====");

		if (KupioneBilety.Count == 0)
		{
			Console.WriteLine("Nie kupiłeś jeszcze żadnych biletów.");
		}
		else
		{
			foreach (var b in KupioneBilety)
			{
				Console.WriteLine($"Film: {b.Film.Tytul}, Miejsce: {b.Miejsce}, Cena: {b.CenaKoncowa()} zł");
			}
		}

		Console.ReadKey();
	}
}


class Program
{
	static void Main(string[] args)
	{
		SystemRezerwacji system = new SystemRezerwacji();
		system.Start();
	}
}
