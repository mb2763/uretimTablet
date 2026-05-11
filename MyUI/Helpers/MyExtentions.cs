namespace MyUI.Helpers
    {
    public static class MyExtentions
        {
        public static SqlSorguModel MikroSorguParcala(this string data)
            {

            //abc * asd * dfe
            //* asd *
            // asd * * * * ** 
            int sira = 0;
            SqlSorguModel mdl = new SqlSorguModel();

            if (data == null)
                {
                mdl.Data = "";
                mdl.Parcalandi = false;
                return mdl;
                }

            var v = data.IndexOf('*');
            if (v == -1)
                {
                mdl.Data = data;
                mdl.Parcalandi = false;
                return mdl;
                }
            string deger = "";
            bool yildizli = false;
            foreach (var item in data)
                {
                if (item == '*')
                    {
                    if (deger.Trim() == "")
                        {
                        yildizli = true;
                        continue;

                        }
                    if (yildizli == false)
                        {
                        mdl.bas = deger;
                        yildizli = true;
                        deger = "";
                        }
                    else
                        {
                        mdl.orta.Add(deger);
                        yildizli = true;
                        deger = "";
                        }
                    }
                else
                    {
                    deger = deger + item;
                    }
                sira++;
                }
            if (deger.Trim() != "")
                {
                if (yildizli)
                    {
                    mdl.son = deger;
                    }
                }
            mdl.Parcalandi = true;
            return mdl;
            }

        public static bool IsNullOrEmpty(this string data)
            {
            if (string.IsNullOrEmpty(data))
                {
                return true;
                }
            return false;
            }
        }

    public class SqlSorguModel
        {

        public bool Parcalandi { get; set; }

        public string Data { get; set; }


        public string bas { get; set; }
        public List<string> orta { get; set; }

        public string son { get; set; }

        public SqlSorguModel()
            {
            orta = new List<string>();
            }

        }
    }
