import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { translations, type Language, type TranslationDictionary } from '@/i18n/translations';

interface LanguageState {
  language: Language;
  setLanguage: (lang: Language) => void;
}

export const useLanguageStore = create<LanguageState>()(
  persist(
    (set) => ({
      language: 'az',
      setLanguage: (language) => set({ language }),
    }),
    {
      name: 'quickbite_lang_v1',
    },
  ),
);

export function useTranslation(): {
  t: TranslationDictionary;
  language: Language;
  setLanguage: (lang: Language) => void;
  locale: string;
} {
  const language = useLanguageStore((s) => s.language);
  const setLanguage = useLanguageStore((s) => s.setLanguage);
  const locale = language === 'az' ? 'az-AZ' : language === 'tr' ? 'tr-TR' : 'en-US';
  return { t: translations[language], language, setLanguage, locale };
}
