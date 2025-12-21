using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RestFullAPI_Swagger_Day003.Model;

namespace RestFullAPI_Swagger_Day003.Data
{
    public class RestFullAPI_Swagger_Day003Context : DbContext
    {
        public RestFullAPI_Swagger_Day003Context (DbContextOptions<RestFullAPI_Swagger_Day003Context> options)
            : base(options)
        {
        }

        public DbSet<RestFullAPI_Swagger_Day003.Model.Product> Product { get; set; } = default!;
    }
}
