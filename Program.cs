namespace Snake;

class Program
{
    struct Posizione
    {
        public int X;
        public int Y;
        public Posizione(int x,int y)
        {
            X=x;
            Y=y;
        }
    }
    static int larghezza=40;
    static int altezza=20;
    static List<Posizione> snake=new List<Posizione>();
    static int dirX =1;
    static int dirY=0;
    static Posizione cibo;
    static Random random = new Random();
    static bool partitaPersa = false;
    static void DisegnaBordi()
    {
        Console.Clear();
        for (int x = 0; x < larghezza; x++)
        {
            Console.SetCursorPosition(x,0);
            Console.Write($"#");
            Console.SetCursorPosition(x,altezza-1);
            Console.Write($"#");
        }
        for (int y = 0; y < altezza; y++)
        {
            Console.SetCursorPosition(0,y);
            Console.Write($"#");
            Console.SetCursorPosition(larghezza-1,y);
            Console.Write($"#");
            
        }

    }
   static void InizializzaSnake()
    {
        snake.Add(new Posizione(10,10));
        snake.Add(new Posizione(9,10));
        snake.Add(new Posizione(8,10));
        for (int i = 0; i < snake.Count; i++)
        {
            Console.SetCursorPosition(snake[i].X,snake[i].Y);
            if (i == 0)
            {
                Console.Write("O"); 
            }
            else
            {
                Console.Write("o"); 
            }
        }
    }
    static void GestisciInput()
    {
        while(Console.KeyAvailable)
        {
            ConsoleKeyInfo Tastopremuto = Console.ReadKey(true);
            switch(Tastopremuto.Key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                    if(dirY !=1) 
                    {
                        dirX = 0; 
                        dirY = -1;
                    }
                    break;
                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    if(dirY != -1)
                    {
                        dirX = 0; 
                        dirY = 1;
                    }
                    break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.A:
                    if(dirX != 1)
                    {
                        dirX = -1;
                        dirY = 0; 
                    }
                    break;
                case ConsoleKey.RightArrow:
                case ConsoleKey.D:
                    if(dirX != -1)
                    {
                        dirX = 1;
                        dirY = 0;
                    }
                    break;
            }
        }
    }
    static Posizione MuoviSnake(bool haMangiato)
    {
        Posizione testa = snake[0];
        Posizione nuovaTesta= new Posizione(testa.X + dirX, testa.Y + dirY);
        if(!haMangiato)
        {
             Posizione coda= snake[snake.Count-1];
            Console.SetCursorPosition(coda.X,coda.Y);
            Console.Write($" ");
            snake.RemoveAt(snake.Count-1);
        }
        snake.Insert(0,nuovaTesta);
        Console.SetCursorPosition(nuovaTesta.X, nuovaTesta.Y);
        Console.Write($"O");
        Console.SetCursorPosition(testa.X, testa.Y);
        Console.Write($"o");
        return nuovaTesta;
       
    }
    static void GeneraCibo()
    {
        bool inSovrapposizione;
        do
        {
            inSovrapposizione=false;
            cibo = new Posizione(random.Next(1,larghezza-1),random.Next(1,altezza-1));
            foreach (Posizione p in snake)
            {
                if(p.X==cibo.X && p.Y==cibo.Y)
                {
                    inSovrapposizione = true;
                    break;

                }
            }
        } while (inSovrapposizione);
        Console.SetCursorPosition(cibo.X,cibo.Y);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"*");
        Console.ResetColor();
    }
    static bool ControllaCollisione(Posizione nuovaTesta,bool haMangiato)
    {
        if(nuovaTesta.X <=0 || nuovaTesta.X >= larghezza-1 || nuovaTesta.Y <=0 || nuovaTesta.Y >= altezza-1)
        {
            return true;
        }
        int limiteControllo;
        if(haMangiato)
        {
            limiteControllo=snake.Count;
        }
        else
        {
            limiteControllo=snake.Count-1;
        }
        for (int i = 0; i < limiteControllo; i++)
        {
            if(snake[i].X==nuovaTesta.X && snake[i].Y == nuovaTesta.Y )
            {
                return true;
            }
        }
        return false;
    }
    static void Main(string[] args)
    {
        Console.CursorVisible = false;
        ConsoleKey tastoFinale;
        int area = (larghezza-2)*(altezza-2);
        do
        {
            partitaPersa=false;
            bool partitaVinta=false;
            dirX=1;
            dirY=0;
            snake.Clear();
            DisegnaBordi();
            InizializzaSnake();
            GeneraCibo();
            while(!partitaPersa && !partitaVinta)
            {
                GestisciInput();
                Posizione testa = snake[0];
                Posizione nuovaTesta = new Posizione (testa.X + dirX, testa.Y + dirY);
                bool haMangiato = (nuovaTesta.X == cibo.X && nuovaTesta.Y == cibo.Y);
                if(ControllaCollisione(nuovaTesta,haMangiato))
                {
                partitaPersa=true;
                break; 
                }
                MuoviSnake(haMangiato);
                Console.SetCursorPosition(0,altezza);
                Console.Write($"Punteggio: {snake.Count -3}" );
                if(snake.Count == area)
                {
                    partitaVinta=true;
                    break;
                }
                if(haMangiato)
                {
                    GeneraCibo();
                }
                Thread.Sleep(120);
            }
            Console.SetCursorPosition(0,altezza +2);
            if(partitaVinta)
            {
                Console.WriteLine($"Hai vinto! Punteggio massimo: {area-3}");
                Console.WriteLine($"Premere [R] per un altra partita");
            }
            else
            {
                Console.WriteLine($"Hai Perso! Punteggio finale: {snake.Count-3}");
            }
            Console.WriteLine($"Premere [R] per un altra partita o [ESC] per uscire");
            do
            {
                tastoFinale=Console.ReadKey(true).Key;
            } while (tastoFinale != ConsoleKey.R && tastoFinale != ConsoleKey.Escape);
        }while(tastoFinale==ConsoleKey.R);    
        
    }
}
