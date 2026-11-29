namespace Ddd.App.DbMongo
{
    public interface IMongoDbConfig
    {
        /// <summary>
        /// The password
        /// </summary>
        string Password { get; set; }
        /// <summary>
        /// The username
        /// </summary>
        string Username { get; set; }
    }
}