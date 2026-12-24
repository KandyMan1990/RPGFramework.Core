using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes the project's shop database to the file a player reads (<see cref="ShopFile" />), and tells whether the file
    /// on disk holds the database as it is now, which the build check refuses it for not doing.
    /// </summary>
    internal static class ShopExport
    {
        internal const string FILE_PATH = "Assets/StreamingAssets/" + ShopFile.FILE_NAME;
        internal const string TITLE     = "Shop Database";

        /// <summary>The paths of the project's shop databases, of which there should be one or none.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            return DatabaseExport.ProjectDatabasePaths<ShopDatabaseAsset>();
        }

        /// <summary>What stops the database being exported in this project, checked against every goods it has and its variable map.</summary>
        internal static string[] ProjectProblems(ShopDatabaseAsset database)
        {
            return Problems(database, ProjectGoods.Find(), VariableNames.InProject(VariableWidth.Bool), new MenuTextValidator());
        }

        /// <summary>
        /// What stops the database being exported, its wares checked against <paramref name="goods" /> and what they are
        /// shown for against <paramref name="bools" />, the map's single Bools; empty when nothing does.
        /// </summary>
        internal static string[] Problems(ShopDatabaseAsset database, IReadOnlyList<IGoodsNames> goods, IReadOnlyList<string> bools, ISheetTexts texts)
        {
            List<string>             problems = new List<string>();
            IReadOnlyList<ShopEntry> shops    = database.Shops;

            for (int i = 0; i < shops.Count; i++)
            {
                ShopEntry shop = shops[i];

                if (!DatabaseExport.AddNameProblem(problems, "Shop", shop.Name, i, IndexOfShop(shops, shop.Name)))
                {
                    continue;
                }

                DatabaseExport.AddKeyProblem(problems, shop.Name, "name key", shop.NameKey, texts);

                for (int j = 0; j < shop.Wares.Count; j++)
                {
                    AddWareProblems(problems, shop, j, goods, bools);
                }
            }

            return problems.ToArray();
        }

        /// <summary>
        /// Everything the file holds: the sheets, the trade sound, and the shops with their wares. Two files with the same
        /// description were written from the same database.
        /// </summary>
        internal static byte[] Describe(ShopDatabaseAsset database)
        {
            IReadOnlyList<ShopEntry> shops  = database.Shops;
            List<string>             sheets = new List<string>();

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            for (int i = 0; i < shops.Count; i++)
            {
                DatabaseExport.AddSheet(sheets, shops[i].NameKey);
            }

            DatabaseExport.WriteSheetNames(writer, sheets);

            writer.Write(database.TradeSound);
            writer.Write((ushort)shops.Count);

            for (int i = 0; i < shops.Count; i++)
            {
                writer.Write(Fnv1a64.Hash(shops[i].Name));
                writer.Write(DatabaseExport.HashOrNone(shops[i].NameKey));
                WriteWares(writer, shops[i].Wares);
            }

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>The file a player reads: the version, then the description.</summary>
        internal static byte[] Write(ShopDatabaseAsset database)
        {
            byte[] description = Describe(database);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteHeader(writer, ShopFile.VERSION, description);

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>Whether a file was written from the database as it is now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, ShopDatabaseAsset database)
        {
            return DatabaseExport.IsCurrent(file, ShopFile.VERSION, Describe(database));
        }

        /// <summary>Whether the project's file holds the database as it is now.</summary>
        internal static bool IsExported(ShopDatabaseAsset database)
        {
            if (!File.Exists(FILE_PATH))
            {
                return false;
            }

            byte[] file = File.ReadAllBytes(FILE_PATH);

            return IsCurrent(file, database);
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(ShopDatabaseAsset database)
        {
            return DatabaseExport.WriteIfChanged(FILE_PATH, Write(database));
        }

        private static void AddWareProblems(List<string> problems, ShopEntry shop, int index, IReadOnlyList<IGoodsNames> goods, IReadOnlyList<string> bools)
        {
            ShopWareEntry ware = shop.Wares[index];

            if (string.IsNullOrEmpty(ware.Name))
            {
                problems.Add($"{shop.Name}'s ware {index} names nothing");
                return;
            }

            IGoodsNames source = FindGoods(goods, ware.Source);

            if (source == null)
            {
                problems.Add($"{shop.Name} sells {ware.Label}, where the project has no goods called {ware.Source}");
            }
            else if (!Holds(source.Names, ware.Name))
            {
                problems.Add($"{shop.Name} sells {ware.Label}, which the project does not have");
            }
            else if (source.GetPrice(ware.Name) == 0)
            {
                problems.Add($"{shop.Name} sells {ware.Label}, which has no price");
            }

            if (IndexOfWare(shop.Wares, ware) != index)
            {
                problems.Add($"{shop.Name} sells {ware.Label} more than once");
            }

            AddShownWhenProblems(problems, shop, ware, bools);
        }

        private static void AddShownWhenProblems(List<string> problems, ShopEntry shop, ShopWareEntry ware, IReadOnlyList<string> bools)
        {
            IReadOnlyList<string> shownWhen = ware.ShownWhen;

            for (int i = 0; i < shownWhen.Count; i++)
            {
                if (string.IsNullOrEmpty(shownWhen[i]))
                {
                    problems.Add($"{shop.Name}'s {ware.Label} is shown when nothing holds, a row of its Shown When left at None");
                }
                else if (!Holds(bools, shownWhen[i]))
                {
                    problems.Add($"{shop.Name}'s {ware.Label} is shown when {shownWhen[i]} holds, which is not a single Bool of the variable map outside Temp");
                }
            }
        }

        private static void WriteWares(BinaryWriter writer, IReadOnlyList<ShopWareEntry> wares)
        {
            writer.Write((ushort)wares.Count);

            for (int i = 0; i < wares.Count; i++)
            {
                IReadOnlyList<string> shownWhen = wares[i].ShownWhen;

                writer.Write(Fnv1a64.Hash(wares[i].Source));
                writer.Write(Fnv1a64.Hash(wares[i].Name));
                writer.Write((ushort)shownWhen.Count);

                for (int j = 0; j < shownWhen.Count; j++)
                {
                    writer.Write(shownWhen[j]);
                }
            }
        }

        private static IGoodsNames FindGoods(IReadOnlyList<IGoodsNames> goods, string source)
        {
            for (int i = 0; i < goods.Count; i++)
            {
                if (goods[i].Source == source)
                {
                    return goods[i];
                }
            }

            return null;
        }

        private static bool Holds(IReadOnlyList<string> names, string name)
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i] == name)
                {
                    return true;
                }
            }

            return false;
        }

        private static int IndexOfShop(IReadOnlyList<ShopEntry> shops, string name)
        {
            for (int i = 0; i < shops.Count; i++)
            {
                if (shops[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Where the first of the wares naming what this one does comes; its own place where it is the only one.</summary>
        private static int IndexOfWare(IReadOnlyList<ShopWareEntry> wares, ShopWareEntry ware)
        {
            for (int i = 0; i < wares.Count; i++)
            {
                if (wares[i].Source == ware.Source && wares[i].Name == ware.Name)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
