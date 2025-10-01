using System;
using System.Collections.Generic;
using System.Linq;

namespace CatanMinimax
{
    // Resource types in Catan
    public enum ResourceType
    {
        Wood,
        Brick,
        Ore,
        Wheat,
        Sheep,
        Desert
    }

    // Development card types
    public enum DevelopmentCardType
    {
        Knight,
        VictoryPoint,
        RoadBuilding,
        Monopoly,
        YearOfPlenty
    }

    // Building types
    public enum BuildingType
    {
        Settlement,
        City,
        Road
    }

    // Game phases
    public enum GamePhase
    {
        Setup,
        MainGame,
        GameEnd
    }

    // Setup phase sub-phases
    public enum SetupPhase
    {
        FirstSettlement,
        FirstRoad,
        SecondSettlement,
        SecondRoad,
        Complete
    }

    // Represents a hexagonal tile on the board
    public class HexTile
    {
        public ResourceType Resource { get; set; }
        public int Number { get; set; } // Dice roll number (2-12, 0 for desert)
        public bool HasRobber { get; set; }

        public HexTile(ResourceType resource, int number)
        {
            Resource = resource;
            Number = number;
            HasRobber = false;
        }
    }

    // Represents a corner where settlements/cities can be built
    public class Corner
    {
        public int Id { get; set; }
        public BuildingType? Building { get; set; }
        public int OwnerId { get; set; } // -1 if no owner
        public bool IsBlocked { get; set; } // Can't build here due to distance rules

        public Corner(int id)
        {
            Id = id;
            Building = null;
            OwnerId = -1;
            IsBlocked = false;
        }
    }

    // Represents an edge where roads can be built
    public class Edge
    {
        public int Id { get; set; }
        public BuildingType? Building { get; set; }
        public int OwnerId { get; set; } // -1 if no owner

        public Edge(int id)
        {
            Id = id;
            Building = null;
            OwnerId = -1;
        }
    }

    // Represents a player's resources and cards
    public class PlayerResources
    {
        public Dictionary<ResourceType, int> Resources { get; set; }
        public List<DevelopmentCardType> DevelopmentCards { get; set; }
        public int KnightsPlayed { get; set; }
        public int VictoryPoints { get; set; }
        public int UnusedRoads { get; set; }
        public int UnusedSettlements { get; set; }
        public int UnusedCities { get; set; }

        public PlayerResources()
        {
            Resources = new Dictionary<ResourceType, int>();
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                Resources[resource] = 0;
            }
            DevelopmentCards = new List<DevelopmentCardType>();
            KnightsPlayed = 0;
            VictoryPoints = 0;
            UnusedRoads = 15; // Standard Catan starting amounts
            UnusedSettlements = 5;
            UnusedCities = 4;
        }

        public int GetTotalResourceCount()
        {
            return Resources.Sum(r => r.Value);
        }
    }

    // Represents the entire game state
    public class GameState
    {
        public HexTile[,] Board { get; set; } // 2D array representing the board
        public List<Corner> Corners { get; set; }
        public List<Edge> Edges { get; set; }
        public List<PlayerResources> Players { get; set; }
        public int CurrentPlayerId { get; set; }
        public GamePhase Phase { get; set; }
        public SetupPhase SetupPhase { get; set; }
        public int TurnNumber { get; set; }
        public bool SetupForwardOrder { get; set; } // true for first round, false for second round
        public int LongestRoadOwner { get; set; } // -1 if none
        public int LargestArmyOwner { get; set; } // -1 if none
        public bool HasRolledDice { get; set; }
        public int LastDiceRoll { get; set; }

        public GameState(int numberOfPlayers = 4)
        {
            InitializeBoard();
            Corners = new List<Corner>();
            Edges = new List<Edge>();
            Players = new List<PlayerResources>();
            for (int i = 0; i < numberOfPlayers; i++)
            {
                Players.Add(new PlayerResources());
            }
            CurrentPlayerId = 0;
            Phase = GamePhase.Setup;
            SetupPhase = SetupPhase.FirstSettlement;
            SetupForwardOrder = true;
            TurnNumber = 1;
            LongestRoadOwner = -1;
            LargestArmyOwner = -1;
            HasRolledDice = false;
            LastDiceRoll = 0;

            InitializeCornersAndEdges();
        }

        private void InitializeBoard()
        {
            // Standard Catan board layout (simplified)
            // This is a basic representation - in a full implementation you'd need
            // the exact hexagonal layout with proper coordinates
            Board = new HexTile[7, 7];

            // Initialize all positions to null first
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    Board[i, j] = null;
                }
            }

            // Initialize with desert in center and other resources around
            // This is a simplified version - real Catan has specific tile placements
            Random random = new Random();

            // Place desert (number 0) in center
            Board[3, 3] = new HexTile(ResourceType.Desert, 0);

            // Place other resources with their numbers
            var resources = new[] { ResourceType.Wood, ResourceType.Brick, ResourceType.Ore, ResourceType.Wheat, ResourceType.Sheep };
            var numbers = new[] { 2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12 };

            int numberIndex = 0;
            for (int i = 0; i < 7 && numberIndex < numbers.Length; i++)
            {
                for (int j = 0; j < 7 && numberIndex < numbers.Length; j++)
                {
                    if (i == 3 && j == 3) continue; // Skip desert center

                    if (IsValidHexPosition(i, j))
                    {
                        var resource = resources[random.Next(resources.Length)];
                        var number = numbers[numberIndex++];
                        Board[i, j] = new HexTile(resource, number);
                    }
                }
            }
        }

        private bool IsValidHexPosition(int i, int j)
        {
            // Define which positions on the 7x7 grid are valid hex positions
            // This represents the standard Catan hexagonal layout
            return (i >= 1 && i <= 5 && j >= 1 && j <= 5) ||
                   (i == 0 && j >= 2 && j <= 4) ||
                   (i == 6 && j >= 2 && j <= 4) ||
                   (i == 1 && (j == 0 || j == 5)) ||
                   (i == 5 && (j == 0 || j == 5));
        }

        public bool IsGameOver()
        {
            return Players.Any(p => p.VictoryPoints >= 10);
        }

        public int GetWinner()
        {
            for (int i = 0; i < Players.Count; i++)
            {
                if (Players[i].VictoryPoints >= 10)
                    return i;
            }
            return -1;
        }

        public bool IsSetupComplete()
        {
            return SetupPhase == SetupPhase.Complete;
        }

        public void AdvanceSetupPhase()
        {
            switch (SetupPhase)
            {
                case SetupPhase.FirstSettlement:
                    // Check if all players have placed their first settlement
                    bool allPlayersHaveFirstSettlement = true;
                    foreach (var player in Players)
                    {
                        if (player.UnusedSettlements >= 4) // Started with 5, placed 1, should have 4 left
                        {
                            allPlayersHaveFirstSettlement = false;
                            break;
                        }
                    }

                    if (allPlayersHaveFirstSettlement)
                    {
                        SetupPhase = SetupPhase.FirstRoad;
                    }
                    break;

                case SetupPhase.FirstRoad:
                    // Check if all players have placed their first road
                    bool allPlayersHaveFirstRoad = true;
                    foreach (var player in Players)
                    {
                        if (player.UnusedRoads >= 14) // Started with 15, placed 1, should have 14 left
                        {
                            allPlayersHaveFirstRoad = false;
                            break;
                        }
                    }

                    if (allPlayersHaveFirstRoad)
                    {
                        SetupPhase = SetupPhase.SecondSettlement;
                        SetupForwardOrder = false; // Reverse order for second round
                        CurrentPlayerId = Players.Count - 1; // Start from last player
                    }
                    break;

                case SetupPhase.SecondSettlement:
                    // Check if all players have placed their second settlement
                    bool allPlayersHaveSecondSettlement = true;
                    foreach (var player in Players)
                    {
                        if (player.UnusedSettlements >= 3) // Started with 5, placed 2, should have 3 left
                        {
                            allPlayersHaveSecondSettlement = false;
                            break;
                        }
                    }

                    if (allPlayersHaveSecondSettlement)
                    {
                        SetupPhase = SetupPhase.SecondRoad;
                    }
                    break;

                case SetupPhase.SecondRoad:
                    // Check if all players have placed their second road
                    bool allPlayersHaveSecondRoad = true;
                    foreach (var player in Players)
                    {
                        if (player.UnusedRoads >= 13) // Started with 15, placed 2, should have 13 left
                        {
                            allPlayersHaveSecondRoad = false;
                            break;
                        }
                    }

                    if (allPlayersHaveSecondRoad)
                    {
                        SetupPhase = SetupPhase.Complete;
                        Phase = GamePhase.MainGame;
                        SetupForwardOrder = true;
                        CurrentPlayerId = Players.Count - 1; // Player who placed last goes first
                    }
                    break;
            }
        }

        public void NextSetupTurn()
        {
            if (SetupForwardOrder)
            {
                CurrentPlayerId = (CurrentPlayerId + 1) % Players.Count;
            }
            else
            {
                CurrentPlayerId = (CurrentPlayerId - 1 + Players.Count) % Players.Count;
            }
        }

        private void InitializeCornersAndEdges()
        {
            // Initialize corners (simplified - in reality would match the hexagonal board layout)
            for (int i = 0; i < 54; i++) // Standard Catan has 54 corners
            {
                Corners.Add(new Corner(i));
            }

            // Initialize edges (simplified - in reality would match the board layout)
            for (int i = 0; i < 72; i++) // Standard Catan has 72 edges
            {
                Edges.Add(new Edge(i));
            }
        }
    }

    // Represents a possible move in the game
    public class GameMove
    {
        public string MoveType { get; set; } // "build_settlement", "build_city", "build_road", "buy_card", "trade", "roll_dice", "move_robber", "play_knight", etc.
        public int PlayerId { get; set; }
        public Dictionary<string, object> Parameters { get; set; } // Flexible parameters for different move types

        public GameMove(string moveType, int playerId)
        {
            MoveType = moveType;
            PlayerId = playerId;
            Parameters = new Dictionary<string, object>();
        }
    }
}