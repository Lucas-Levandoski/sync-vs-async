using LS_MI_Service.Data;
using System;
using System.IO;
using System.Text;
using LS_MI_Service.Models;
using System.Xml.Serialization;
using System.Threading.Tasks;

namespace LS_MI_Service.Classes
{
    public class Process
    {
        private MiContext MiContext { get; }
        private bool LogException { get; }

        public Process(MiContext miContext, bool logException)
        {
            MiContext = miContext;
            LogException = logException;
        }

        public int Route(string request)
        {
            try
            {
                var mStream = new MemoryStream(Encoding.UTF8.GetBytes(request));
                var deserializer = new XmlSerializer(typeof(RatingsRequest));
                var rating = (RatingsRequest)deserializer.Deserialize(mStream);

                var newRating = new Ratings
                {
                    RApplUid = rating.ApplicationId,
                    RProvider = rating.Provider,
                    RPersonalClientId = rating.RatingClientId,
                    RRiskBenefitId = rating.RatingRiskId,
                    RType = rating.Type,
                    RRiskEvent = rating.RatingRiskEvent,
                    RTotalRating = rating.RatingValue
                };

                var savedEntity = MiContext.Ratings.Add(newRating);
                MiContext.SaveChanges();

                return savedEntity.Entity.RUid;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error here {ex.Message}");
                throw;
            }
        }
        
        

        public async Task<int> RouteAsync(string request)
        {
            try
            {
                var mStream = new MemoryStream(Encoding.UTF8.GetBytes(request));
                var deserializer = new XmlSerializer(typeof(RatingsRequest));
                var rating = (RatingsRequest)deserializer.Deserialize(mStream);

                var newRating = new Ratings
                    {
                        RApplUid = rating.ApplicationId,
                        RProvider = rating.Provider,
                        RPersonalClientId = rating.RatingClientId,
                        RRiskBenefitId = rating.RatingRiskId,
                        RType = rating.Type,
                        RRiskEvent = rating.RatingRiskEvent,
                        RTotalRating = rating.RatingValue
                    };

                var savedEntity = await MiContext.Ratings.AddAsync(newRating);
                await MiContext.SaveChangesAsync();


                return savedEntity.Entity.RUid;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error here {ex.Message}");
                throw;
            }
        }
    }
}
