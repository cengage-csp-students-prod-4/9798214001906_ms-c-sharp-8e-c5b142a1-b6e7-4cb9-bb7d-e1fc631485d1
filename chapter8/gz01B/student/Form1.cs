using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WarCardGameGUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        const int CARDSINDECK = 52;
        const int CARDSINSUIT = 13;
        static Random ranNumberGenerator = new Random();
        int deals = 0;
        int[] allCards = new int[CARDSINDECK];
        int computerScore = 0;
        int playerScore = 0;
        private void DealButton_Click(object sender, EventArgs e)
        {
            // Write code to handle the DealButton_Click event here
        }
        public void FillDeck(int[] allCards)
        {
            // Write code to fill the deck here
        }
        public void SelectCard(int[] allCards, out int suit, out int val)
        {
            // Write code to select a card that has not been previously drawn here
        }
        private void PlayButton_Click(object sender, EventArgs e)
        {
            // Write code to start the game here
        }
    }
}