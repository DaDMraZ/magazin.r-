using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace magazin
{
    public static class APIClass
    {
        public static double temp;
        public static void Weather()
        {
            
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://weather.visualcrossing.com/VisualCrossingWebServices/rest/services/timeline/Ulyanovsk/today?unitGroup=metric&elements=datetime%2Ctemp%2Ctempmax%2Ctempmin&include=current&key=3T4PZGXJFV3FD7SCAF2PQ3NF3&contentType=json");


            HttpWebResponse response = (HttpWebResponse)request.GetResponse();    
        
            Stream stream = response.GetResponseStream();   
            StreamReader reader = new StreamReader(stream);
            string str = reader.ReadToEnd(); 
            response.Close();


            dynamic w = JsonConvert.DeserializeObject(str);

            
            string temper = w.currentConditions.temp.ToString();
            temp = Convert.ToDouble(temper);
        }                                                                                                        
    }
}
