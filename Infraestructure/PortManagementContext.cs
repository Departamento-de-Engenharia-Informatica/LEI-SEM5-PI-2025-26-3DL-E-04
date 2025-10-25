// ... (inside PortManagementContext)

    // ADD THIS DBSET
    public DbSet<VesselVisitNotification> VesselVisitNotifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ADD THIS LINE
        modelBuilder.ApplyConfiguration(new VesselVisitNotificationEntityTypeConfiguration());

        // ... (Rest configurations like DockEntityTypeConfiguration)
    }

// ...