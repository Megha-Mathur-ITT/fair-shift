export interface Skill {
  skillId: number;
  name: string;
  code: string;
  isActive: boolean;
}

export interface CreateSkillRequest {
  name: string;
  code: string;
}

export interface UpdateSkillRequest {
  name: string;
  isActive: boolean;
}
