export interface AudienceSummary {
  id: string;
  name: string;
  description?: string | null;
  segment: string;
  leadCount: number;
  createdAt: string;
}

export interface LeadScore {
  fit: number;
  intent: number;
  engagement: number;
  composite: number;
  tier: string;
  scoredAt: string;
}

export interface Lead {
  id: string;
  audienceId: string;
  fullName: string;
  title: string;
  company: string;
  industry: string;
  companySize: number;
  region: string;
  seniority: string;
  fitSignal: number;
  intentSignal: number;
  engagementSignal: number;
  tags: string[];
  score?: LeadScore | null;
}

export interface Persona {
  id: string;
  audienceId: string;
  name: string;
  headline: string;
  summary: string;
  traits: string[];
  painPoints: string[];
  goals: string[];
  messagingAngles: string[];
  industries: string[];
  typicalTitle: string;
  generatedAt: string;
}

export interface ChatTurn {
  id: string;
  audienceId: string;
  role: string;
  content: string;
  refused: boolean;
  createdAt: string;
}
