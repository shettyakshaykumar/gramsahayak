using GramSahayak.Application;
using GramSahayak.Domain;

namespace GramSahayak.Infrastructure;

public sealed class MockAIConversationService(ISchemeService schemes) : IAIConversationService
{
    public async Task<ConversationResponseDto> RespondAsync(ConversationRequestDto request, CancellationToken cancellationToken = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language) ? "en" : request.Language;
        var text = request.Message.Trim();
        var lower = text.ToLowerInvariant();
        var context = request.Context ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var conversationId = string.IsNullOrWhiteSpace(request.ConversationId) ? Guid.NewGuid().ToString("N") : request.ConversationId;

        if (lower.Contains("housing") || lower.Contains("house") || lower.Contains("ಉರುಡು") || lower.Contains("ಆವರ") || lower.Contains(" आवास") || lower.Contains("వసతి") || lower.Contains("வீடு"))
        {
            if (!context.ContainsKey("state") && !lower.Contains("karnataka") && !lower.Contains("ಕರ್ನಾಟಕ") && !lower.Contains("कर्नाटक") && !lower.Contains("కర్ణాటక") && !lower.Contains("கர்நாடக"))
            {
                var question = Localize(language, "Which state do you live in?", "ನೀವು ಯಾವ ರಾಜ್ಯದಲ್ಲಿ ವಾಸಿಸುತ್ತೀರಿ?", "आप किस राज्य में रहते हैं?", "మీరు ఏ రాష్ట్రంలో ఉంటున్నారు?", "நீங்கள் எந்த மாநிலத்தில் வசிக்கிறீர்கள்?");
                return new ConversationResponseDto(Localize(language, "I can help you review housing assistance.", "ವಸತಿ ಸಹಾಯದ ಬಗ್ಗೆ ನಾನು ನಿಮಗೆ ಸಹಾಯ ಮಾಡಬಹುದು.", "मैं आवास सहायता की जानकारी में आपकी मदद कर सकता हूँ।", "గృహ సహాయం గురించి నేను మీకు సహాయం చేయగలను.", "வீட்டு உதவியைப் பற்றி நான் உதவலாம்."), conversationId, question, ["Check housing schemes", "Ask about documents"], language, ["GS-HOUSING-DEMO-001"]);
            }
            if (!context.ContainsKey("district") && !lower.Contains("udupi") && !lower.Contains("ಉಡುಪಿ") && !lower.Contains("उडुपी") && !lower.Contains("ఉడుపి") && !lower.Contains("உடுப்பி"))
            {
                var question = Localize(language, "Which district in the state do you live in?", "ನೀವು ಯಾವ ಜಿಲ್ಲೆಯಲ್ಲಿ ವಾಸಿಸುತ್ತೀರಿ?", "आप किस जिले में रहते हैं?", "మీరు ఏ జిల్లాలో ఉంటున్నారు?", "நீங்கள் எந்த மாவட்டத்தில் வசிக்கிறீர்கள்?");
                return new ConversationResponseDto(Localize(language, "Thank you. Your state helps identify applicable options.", "ಧನ್ಯವಾದಗಳು. ನಿಮ್ಮ ರಾಜ್ಯ ಅನ್ವಯವಾಗುವ ಆಯ್ಕೆಗಳನ್ನು ಗುರುತಿಸಲು ಸಹಾಯ ಮಾಡುತ್ತದೆ.", "धन्यवाद। आपका राज्य लागू विकल्प पहचानने में मदद करता है।", "ధన్యవాదాలు. మీ రాష్ట్రం వర్తించే ఎంపికలను గుర్తించడంలో సహాయపడుతుంది.", "நன்றி. உங்கள் மாநிலம் பொருந்தும் வாய்ப்புகளை அடையாளம் காண உதவுகிறது."), conversationId, question, ["Continue housing check", "See official sources"], language, ["GS-HOUSING-DEMO-001"]);
            }
            if (!context.ContainsKey("houseOwned"))
            {
                var question = Localize(language, "Do you or your family currently own a permanent house?", "ನೀವು ಅಥವಾ ನಿಮ್ಮ ಕುಟುಂಬಕ್ಕೆ ಈಗ ಶಾಶ್ವತ ಮನೆ ಇದ್ದೇಯೇ?", "क्या आपके या आपके परिवार के पास वर्तमान में पक्का मकान है?", "మీకు లేదా మీ కుటుంబానికి ప్రస్తుతం శాశ్వత ఇల్లు ఉందా?", "உங்களுக்கோ உங்கள் குடும்பத்திற்கோ நிரந்தர வீடு இருக்கிறதா?");
                return new ConversationResponseDto(Localize(language, "Thank you. One final detail will help us review the options; this does not determine eligibility.", "ಧನ್ಯವಾದಗಳು. ಇದು ಅರ್ಹತೆಯನ್ನು ನಿರ್ಧರಿಸುವುದಿಲ್ಲ; ಆಯ್ಕೆಗಳನ್ನು ಪರಿಶೀಲಿಸಲು ಒಂದು ವಿವರ ಸಹಾಯ ಮಾಡುತ್ತದೆ.", "धन्यवाद। यह पात्रता तय नहीं करता; विकल्प देखने में एक अंतिम विवरण मदद करेगा।", "ధన్యవాదాలు. ఇది అర్హతను నిర్ణయించదు; ఎంపికలను పరిశీలించడానికి ఒక చివరి వివరంతో సహాయపడుతుంది.", "நன்றி. இது தகுதியை தீர்மானிக்காது; வாய்ப்புகளை பார்க்க ஒரு தகவல் உதவும்."), conversationId, question, ["Answer ownership question", "Review housing schemes"], language, ["GS-HOUSING-DEMO-001"]);
            }

            var scheme = (await schemes.GetSchemesAsync(cancellationToken)).FirstOrDefault(s => s.Id == "GS-HOUSING-DEMO-001");
            if (scheme is null) return new ConversationResponseDto(Localize(language, "Housing assistance information is unavailable.", "ವಸತಿ ಸಹಾಯ ಮಾಹಿತಿ ಲಭ್ಯವಿಲ್ಲ.", "आवास सहायता की जानकारी उपलब्ध नहीं है।", "గృహ సహాయ సమాచారం అందుబాటులో లేదు.", "வீட்டு உதவித் தகவல் கிடைக்கவில்லை."), conversationId, null, ["Ask another question"], language);
            return HousingResponse(scheme, conversationId, language);
        }

        if (lower.Contains("farmer") || lower.Contains("agri") || lower.Contains("ರೈತ") || lower.Contains("किसान") || lower.Contains("రైతు") || lower.Contains("விவசாய") )
        {
            var scheme = (await schemes.GetSchemesAsync(cancellationToken)).FirstOrDefault(s => s.Category == "Farmer support");
            if (scheme is not null) return GeneralSchemeResponse(scheme, conversationId, language);
        }
        if (lower.Contains("pension") || lower.Contains("senior") || lower.Contains("ವೃದ್ಧ") || lower.Contains("पेंशन") || lower.Contains("పెన్షన్") || lower.Contains("ஓய்வூதியம்"))
        {
            var scheme = (await schemes.GetSchemesAsync(cancellationToken)).FirstOrDefault(s => s.Category == "Senior citizen pension");
            if (scheme is not null) return GeneralSchemeResponse(scheme, conversationId, language);
        }
        if (lower.Contains("ration") || lower.Contains("ರೇಷನ್") || lower.Contains("राशन") || lower.Contains("రేషన్") || lower.Contains("ரேஷன்"))
        {
            var scheme = (await schemes.GetSchemesAsync(cancellationToken)).FirstOrDefault(s => s.Category == "Ration card services");
            if (scheme is not null) return GeneralSchemeResponse(scheme, conversationId, language);
        }

        var fallback = Localize(language,
            "I can help. Please tell me whether you need housing assistance, farmer support, a senior citizen pension, ration card services, or employment support.",
            "ನಾನು ಸಹಾಯ ಮಾಡಬಹುದು. ನಿಮಗೆ ವಸತಿ ಸಹಾಯ, ರೈತ ಸಹಾಯ, ವೃದ್ಧ ಪಿಂಚಣಿ, ರೇಷನ್ ಕಾರ್ಡ್ ಸೇವೆ ಅಥವಾ ಉದ್ಯೋಗ ಸಹಾಯ ಬೇಕೇ ಎಂದು ಹೇಳಿ.",
            "मैं मदद कर सकता हूँ। बताइए आपको आवास सहायता, किसान सहायता, वरिष्ठ नागरिक पेंशन, राशन कार्ड सेवा या रोजगार सहायता चाहिए।",
            "నేను సహాయం చేయగలను. మీకు గృహ సహాయం, రైతు సహాయం, వృద్ధుల పెన్షన్, రేషన్ కార్డ్ సేవలు లేదా ఉపాధి సహాయం అవసరమా చెప్పండి.",
            "நான் உதவலாம். வீட்டு உதவி, விவசாய உதவி, மூத்தோர் ஓய்வூதியம், ரேஷன் கார்டு சேவைகள் அல்லது வேலைவாய்ப்பு உதவி தேவையா சொல்லுங்கள்.");
        return new ConversationResponseDto(fallback, conversationId, null, ["Housing assistance", "Farmer benefits", "Senior citizen pension", "Ration card"], language);
    }

    private static ConversationResponseDto HousingResponse(Scheme scheme, string id, string language) => new(
        Localize(language,
            $"What is the scheme? {scheme.Description}\nWho may qualify? These are general sample criteria only: {string.Join("; ", scheme.EligibilityCriteria)}\nWhat benefits are available? {string.Join("; ", scheme.Benefits)}\nWhich documents may be required? {string.Join("; ", scheme.RequiredDocuments)}\nHow can someone apply? {string.Join("; ", scheme.ApplicationProcedure)}\nWhere to confirm officially? Use a government source: {scheme.OfficialInformationUrl}",
            $"ಈ ಯೋಜನೆ ಏನು? {scheme.Description}\nಯಾರು ಅರ್ಹರಾಗಬಹುದು? ಇವು ಸಾಮಾನ್ಯ ಡೆಮೊ ಮಾನದಂಡಗಳು ಮಾತ್ರ: {string.Join("; ", scheme.EligibilityCriteria)}\nಯಾವ ಲಾಭಗಳು ಲಭ್ಯ? {string.Join("; ", scheme.Benefits)}\nಯಾವ ದಾಖಲೆಗಳು ಬೇಕಾಗಬಹುದು? {string.Join("; ", scheme.RequiredDocuments)}\nಅರ್ಜಿ ಹೇಗೆ ಸಲ್ಲಿಸುವುದು? {string.Join("; ", scheme.ApplicationProcedure)}\nಅಧಿಕೃತ ದೃಢೀಕರಣ ಎಲ್ಲಿ? {scheme.OfficialInformationUrl}",
            $"यह योजना क्या है? {scheme.Description}\nकौन पात्र हो सकता है? ये केवल सामान्य डेमो मानदंड हैं: {string.Join("; ", scheme.EligibilityCriteria)}\nक्या लाभ उपलब्ध हैं? {string.Join("; ", scheme.Benefits)}\nकिन दस्तावेज़ों की आवश्यकता हो सकती है? {string.Join("; ", scheme.RequiredDocuments)}\nआवेदन कैसे करें? {string.Join("; ", scheme.ApplicationProcedure)}\nआधिकारिक पुष्टि कहाँ करें? {scheme.OfficialInformationUrl}",
            $"ఈ పథకం ఏమిటి? {scheme.Description}\nఎవరు అర్హులు? ఇవి సాధారణ డెమో అర్హతలు మాత్రమే: {string.Join("; ", scheme.EligibilityCriteria)}\nఏ ప్రయోజనాలు ఉన్నాయి? {string.Join("; ", scheme.Benefits)}\nఏ పత్రాలు అవసరం? {string.Join("; ", scheme.RequiredDocuments)}\nదరఖాస్తు ఎలా చేయాలి? {string.Join("; ", scheme.ApplicationProcedure)}\nఅధికారికంగా ఎక్కడ నిర్ధారించాలి? {scheme.OfficialInformationUrl}",
            $"இந்தத் திட்டம் என்ன? {scheme.Description}\nயார் தகுதியுடையவர்? இவை பொதுவான மாதிரி நிபந்தனைகள் மட்டுமே: {string.Join("; ", scheme.EligibilityCriteria)}\nஎன்ன நன்மைகள் கிடைக்கும்? {string.Join("; ", scheme.Benefits)}\nஎன்ன ஆவணங்கள் தேவைப்படலாம்? {string.Join("; ", scheme.RequiredDocuments)}\nவிண்ணப்பிப்பது எப்படி? {string.Join("; ", scheme.ApplicationProcedure)}\nஅதிகாரப்பூர்வ உறுதிப்படுத்தல் எங்கு? {scheme.OfficialInformationUrl}"), id, null, ["View all documents", "Check another scheme", "Find local office"], language, [scheme.Id]);

    private static ConversationResponseDto GeneralSchemeResponse(Scheme scheme, string id, string language) => new(
        Localize(language,
            $"What is the scheme? {scheme.Description}\nWho may qualify? {string.Join("; ", scheme.EligibilityCriteria)}\nWhat benefits are available? {string.Join("; ", scheme.Benefits)}\nWhich documents may be required? {string.Join("; ", scheme.RequiredDocuments)}\nHow can someone apply? {string.Join("; ", scheme.ApplicationProcedure)}\nWhere to confirm officially? {scheme.OfficialInformationUrl}",
            $"ಯೋಜನೆ ಏನು? {scheme.Description}\nಯಾರು ಅರ್ಹರಾಗಬಹುದು? {string.Join("; ", scheme.EligibilityCriteria)}\nಯಾವ ಲಾಭಗಳು ಲಭ್ಯ? {string.Join("; ", scheme.Benefits)}\nಯಾವ ದಾಖಲೆಗಳು ಬೇಕಾಗಬಹುದು? {string.Join("; ", scheme.RequiredDocuments)}\nಅರ್ಜಿ ಹೇಗೆ ಸಲ್ಲಿಸುವುದು? {string.Join("; ", scheme.ApplicationProcedure)}\nಅಧಿಕೃತ ದೃಢೀಕರಣ ಎಲ್ಲಿ? {scheme.OfficialInformationUrl}",
            $"यह योजना क्या है? {scheme.Description}\nकौन पात्र हो सकता है? {string.Join("; ", scheme.EligibilityCriteria)}\nक्या लाभ उपलब्ध हैं? {string.Join("; ", scheme.Benefits)}\nकिन दस्तावेज़ों की आवश्यकता हो सकती है? {string.Join("; ", scheme.RequiredDocuments)}\nआवेदन कैसे करें? {string.Join("; ", scheme.ApplicationProcedure)}\nआधिकारिक पुष्टि कहाँ करें? {scheme.OfficialInformationUrl}",
            $"ఈ పథకం ఏమిటి? {scheme.Description}\nఎవరు అర్హులు? {string.Join("; ", scheme.EligibilityCriteria)}\nఏ ప్రయోజనాలు ఉన్నాయి? {string.Join("; ", scheme.Benefits)}\nఏ పత్రాలు అవసరం? {string.Join("; ", scheme.RequiredDocuments)}\nదరఖాస్తు ఎలా చేయాలి? {string.Join("; ", scheme.ApplicationProcedure)}\nఅధికారికంగా ఎక్కడ నిర్ధారించాలి? {scheme.OfficialInformationUrl}",
            $"இந்தத் திட்டம் என்ன? {scheme.Description}\nயார் தகுதியுடையவர்? {string.Join("; ", scheme.EligibilityCriteria)}\nஎன்ன நன்மைகள் கிடைக்கும்? {string.Join("; ", scheme.Benefits)}\nஎன்ன ஆவணங்கள் தேவைப்படலாம்? {string.Join("; ", scheme.RequiredDocuments)}\nவிண்ணப்பிப்பது எப்படி? {string.Join("; ", scheme.ApplicationProcedure)}\nஅதிகாரப்பூர்வ உறுதிப்படுத்தல் எங்கு? {scheme.OfficialInformationUrl}"), id, null, ["Ask a follow-up", "View another scheme"], language, [scheme.Id]);

    private static string Localize(string language, string en, string kn, string hi, string te, string ta) => language switch
    {
        "kn" => kn,
        "hi" => hi,
        "te" => te,
        "ta" => ta,
        _ => en
    };
}
