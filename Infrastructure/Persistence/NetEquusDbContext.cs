using Domain.Entities;
using Domain.Entities.Breeds;
using Domain.Entities.Genetics;
using Domain.Entities.Horse;
using Domain.Entities.HorseModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Persistence
{
    public class NetEquusDbContext : DbContext
    {
        public NetEquusDbContext(DbContextOptions<NetEquusDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; }

        public virtual DbSet<NPC> NPCs { get; set; }

        public virtual DbSet<Horse> Horses { get; set; }

        public virtual DbSet<GeneCollection> GeneCollections { get; set; }

        public virtual DbSet<Breed> Breeds { get; set; }

        public virtual DbSet<GeneDefinition> GeneDefinitions { get; set; }

        public virtual DbSet<HorseModel> HorseModels { get; set; }

        public virtual DbSet<CoatColor> CoatColors { get; set; }

        public virtual DbSet<HairColor> HairColors { get; set; }

        public virtual DbSet<HorseAppearance> HorseAppearances { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GeneDefinition>(entity =>
            {
                entity.OwnsOne(gd => gd.DominanceOrder);
            });

            modelBuilder.Entity<Breed>(entity =>
            {
                entity.OwnsOne(b => b.CustomProbabilities);


            });
            modelBuilder.Entity<HorseModel>(entity =>
            {
                entity.HasMany(hm => hm.Coats)
                    .WithOne()
                    .HasForeignKey(c => c.ModelId)
                    .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<HorseModel>()
                    .HasMany(hm => hm.HairColors)
                    .WithOne()
                    .HasForeignKey(hc => hc.ModelId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Horse>(entity =>
            {
                entity.OwnsOne(h => h.GeneCollection, gc =>
                {
                    gc.OwnsMany(g => g.Genotypes, genotype =>
                    {
                        genotype.ToTable("Genotypes");

                        genotype.WithOwner()
                            .HasForeignKey("HorseId");

                        genotype.HasKey("HorseId", nameof(Genotype.Name));
                    });
                });

              
            });

            modelBuilder.Entity<HorseAppearance>(appearance =>
            {
                appearance.HasKey(a => a.AppearanceId);

                appearance.Property(a => a.Layers)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                        v => JsonSerializer.Deserialize<List<AppearanceLayer>>(
                            v, (JsonSerializerOptions?)null)
                    )
                    .HasColumnType("nvarchar(max)");

                appearance.Property(a => a.HairLayer)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                        v => JsonSerializer.Deserialize<HairLayer>(
                            v, (JsonSerializerOptions?)null)
                    )
                    .HasColumnType("nvarchar(max)");
            });

            modelBuilder.Entity<Horse>()
                .HasOne(h => h.HorseAppearance)
                .WithOne()
                .HasForeignKey<Horse>(h => h.AppearanceId)
                .HasPrincipalKey<HorseAppearance>(a => a.AppearanceId);



        }
    }
}
