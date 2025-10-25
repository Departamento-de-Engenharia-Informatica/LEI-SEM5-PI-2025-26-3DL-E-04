// ... (Inside the class PortManagementContext)

    // ADD THIS DBSETS
    public DbSet<StaffMember> StaffMembers { get; set; }
    public DbSet<Qualification> Qualifications { get; set; }
// ... (inside PortManagementContext)

    // ADD THIS DBSET
    public DbSet<VesselVisitNotification> VesselVisitNotifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ADD THESE LINES
        modelBuilder.ApplyConfiguration(new StaffMemberEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new QualificationEntityTypeConfiguration());

        // ... (Other configurations)
        // ADD THIS LINE
        modelBuilder.ApplyConfiguration(new VesselVisitNotificationEntityTypeConfiguration());

        // ... (Rest configurations like DockEntityTypeConfiguration)
    }

// ...