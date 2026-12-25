namespace PindahWebsite3.Data;

/// <summary>Draft story copy for the first customers. Edit freely in Admin &gt; Customers.</summary>
public static class CustomerStorySeedContent
{
    public const string LongRangeSummary =
        "A pharmacy that moved from scattered stock, sales and patient records to one connected BasaRx system.";

    public static string LongRangeStory(string branch, string sister) => $"""
        Long Range Pharmacy {branch}, together with its sister pharmacy at {sister}, was running on old systems that had grown up one pharmacy at a time. Stock lived in one place, sales in another, and patient and prescription details in notebooks and spreadsheets. Simple questions, such as which branch had a medicine in stock, what was close to expiry or what a patient last collected, meant phone calls between shops and counting by hand.

        That is the real cost of scattered data in a pharmacy: time lost at the counter, medicines that quietly expire on the shelf, and owners who see the true numbers days after the fact.

        Pindah replaced the patchwork with BasaRx, our pharmacy and clinic management platform. Both pharmacies now work from one patient record, one medicine catalogue and one ledger. Dispensing, first-expiry-first-out stock control, tills and reporting live in the same system, so every sale updates stock as it happens and the owner can see every branch from a single screen.

        The goal was simple: a pharmacy group that runs as one business instead of separate shops, with stock, sales and patient history you can trust at every counter.
        """;

    public const string BrightPharmacySummary =
        "A busy pharmacy moved off disconnected legacy tools onto a single BasaRx system for dispensing, stock and reporting.";

    public static string BrightPharmacyStory(string branch, string sister) => $"""
        Bright Pharmacy {branch}, with its sister pharmacy at {sister}, was held back by old software and scattered data. Each shop had its own stock records, its own way of recording prescriptions and its own end-of-day spreadsheet. Head office had to wait for reports, and reconciling one branch against the other was a job in itself.

        Modern pharmacy retail does not forgive that. Medicines have batches and expiry dates, customers expect their history to be known the moment they walk in, and owners need today's numbers, not last week's.

        Pindah put both pharmacies on BasaRx. Dispensing, batch and expiry-aware stock, tills in USD and ZiG, and patient records now share one platform. A medicine sold at {branch} is reflected in stock straight away, and what was dispensed to a patient at {sister} is visible wherever they are served next.

        The outcome is a pharmacy that is easier to run and easier to trust: one source of truth for the counter, the stockroom and the owner's desk.
        """;

    public const string TrinitySummary =
        "Medicine deliveries across branches are now scheduled once, kept in sync and tracked through to proof of delivery.";

    public const string TrinityStory = """
        Deliveries are where a pharmacy's service promise is won or lost. At Trinity Pharmacy the number of deliveries kept growing, but the way they were managed did not. Orders were passed along by phone and message, routes were planned from memory, and every branch held its own idea of what was going out and when.

        That created loopholes. Deliveries were promised twice or missed altogether, medicines left the shop without a clear record of who carried them, and there was no dependable proof that a patient had received their order. Delivery schedules differed from branch to branch, so inconsistencies were inevitable, and sorting them out took staff away from patients.

        Trinity now runs deliveries on the Pindah logistics module. Every branch works from the same delivery schedule, kept in sync across the business. A medicine delivery is planned once, assigned to a driver and a trip, and followed through to proof of delivery. Dispatch can see what is out, what is late and what is complete without chasing anyone.

        One schedule, one record for every delivery, and a service that holds up as volumes grow.
        """;

    public const string BrightDistributionSummary =
        "A pharmaceutical wholesaler moved to a full Pindah ERP so stock, orders, invoicing and delivery run reliably in one place.";

    public const string BrightDistributionStory = """
        Distributing pharmaceutical products is unforgiving. Every box has a batch and an expiry date, every order has to be picked, invoiced and delivered correctly, and a wholesaler that cannot answer "do we have it, and where?" loses customers to one that can. Bright Distribution's head office and warehouse were running on disconnected tools: stock counts in one place, orders and invoices in another, finance somewhere else, and plenty of re-typing in between.

        What Bright Distribution asked for was not another point solution but a full ERP it could rely on. Pindah implemented it across the business: purchasing and goods receiving, batch and expiry-aware warehouse stock, sales orders and invoicing, customer accounts, and the general ledger underneath, all drawing on one data model in USD and ZiG.

        Because every module shares the same records, a pharmacy order flows from quotation to pick list to invoice to delivery without being captured twice, and stock and finance agree because they are the same data. Management sees stock on hand, receivables and sales as they stand today, instead of waiting for month-end reconciliations.

        The result is a distributor that can serve its pharmacies consistently, with the controls a regulated product demands.
        """;

    public const string UniversityOfZimbabweSummary =
        "The Faculty of Agriculture formulates optimised animal feeds with Pindah feed formulation software.";

    public const string UniversityOfZimbabweStory = """
        Feed is the largest cost in livestock production, and getting a ration right means balancing dozens of ingredients against the nutrient requirements of each species and stage of growth. In the Faculty of Agriculture at the University of Zimbabwe, working that out by hand or in sprawling spreadsheets was slow, hard to repeat and hard to teach from.

        The faculty asked for software built for the job. Pindah delivered feed formulation software that lets staff and students define ingredients with their nutrient values and prices, set the nutrient targets for the animal, and have the system find an optimised mix that meets those targets at the lowest cost. Changing an ingredient price or a requirement and re-running the formulation takes moments, so alternatives can be compared quickly.

        For teaching, students see the trade-offs between cost and nutrition directly instead of taking them on trust. For research and extension work, formulations are consistent, documented and easy to repeat.

        It is a practical tool for a faculty that trains the people who will feed Zimbabwe's livestock.
        """;

    public const string ZibSummary =
        "Zimbabwe Insurance Brokers replicates its servers to Pindah infrastructure so client records and operations survive an outage.";

    public const string ZibStory = """
        An insurance broker runs on records: client policies, claims files, correspondence and accounts, much of which must be kept for years. When the servers holding them fail, whether through hardware faults, power problems or something worse, the business stops, and trust is hard to win back.

        Zimbabwe Insurance Brokers wanted its data protected beyond the walls of its own office. Pindah now replicates the company's servers to Pindah's own infrastructure, so an up-to-date copy of its systems is held off-site and under managed care. If something goes wrong on the primary servers, ZIB is not starting from a backup tape or last month's export.

        For the brokerage this means continuity for its staff and clients, stronger answers to the questions auditors and regulators ask about resilience and record keeping, and the freedom to focus on advising clients rather than worrying about its servers.
        """;

    public const string TransnationalAutoSummary =
        "A vehicle service workshop runs job cards, quotations, invoices, customers and service histories in one system.";

    public const string TransnationalAutoStory = """
        In a busy workshop, paper is the enemy. Job cards get lost under greasy hands, quotations are written on one pad and invoices on another, and when a customer returns, nobody can say quickly what was done to their vehicle last time. Transnational Auto needed that to stop.

        Pindah built the workshop a system that follows a vehicle from the front desk to the final invoice. A customer and their vehicle are recorded once. A quotation is raised and, when approved, becomes a job card for the technicians. Parts and labour are captured against the job, and the invoice is generated from the same record, with nothing re-typed.

        Every job adds to the vehicle's service history, so the next visit starts with the facts: previous work, recurring faults and what is due. Managers can see which jobs are open, what has been quoted and what is still to be billed.

        Fewer lost details, faster quotes and invoices, and customers who see a workshop that knows their vehicle.
        """;
}
