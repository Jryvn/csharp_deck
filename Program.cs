//shuffle a deck of cards
Random random = new Random();
string[] deck = new string[52];
string[] suits = { "spades", "hearts", "clubs", "diamonds" };
int place = 0;
for (int s = 0; s < suits.Length; s++)
{
    for (int r = 1; r <= 13; r++)
    {
        string rank;
        switch (r)
        {
            case 1:
                rank = "ace";
                break;
            case 11:
                rank = "jack";
                break;
            case 12:
                rank = "queen";
                break;
            case 13:
                rank = "king";
                break;
            default:
                rank = r.ToString();
                break;
        }
        string card = rank + " of " + suits[s];
        deck[place] = card;
        place++;
    }
}

for (int i = deck.Length - 1; i >= 0; i--)
{
    place = random.Next(i);
    string temp = deck[i];
    deck[i] = deck[place];
    deck[place] = temp;
}
for (int card = 0; card < deck.Length; card++)
    Console.WriteLine(deck[card]);
