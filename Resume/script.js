const panel = document.querySelector('.section-panel');
const controls = panel.querySelectorAll('input[aria-controls]');
const userForm = document.getElementById('user-form');
const userIndexInput = document.getElementById('user-index');
const userStatus = document.getElementById('user-status');
const loadButton = userForm.querySelector('button[type="submit"]');

for (const control of controls) {
  const section = document.getElementById(control.getAttribute('aria-controls'));
  if (!section) {
    throw new Error(`Nie znaleziono sekcji: ${control.getAttribute('aria-controls')}`);
  }

  section.hidden = !control.checked;
  control.addEventListener('change', () => {
    section.hidden = !control.checked;
  });
}

panel.hidden = false;

function isUserProfile(profile) {
  return profile !== null
    && typeof profile === 'object'
    && typeof profile.userId === 'number'
    && typeof profile.firstName === 'string'
    && typeof profile.lastName === 'string'
    && typeof profile.email === 'string'
    && typeof profile.phoneNumber === 'string'
    && typeof profile.city === 'string'
    && typeof profile.country === 'string';
}

function isHttpUrl(value) {
  try {
    return ['http:', 'https:'].includes(new URL(value).protocol);
  } catch {
    return false;
  }
}

function isUserLinks(links) {
  return Array.isArray(links) && links.every(link =>
    link !== null
      && typeof link === 'object'
      && Number.isSafeInteger(link.linkId)
      && Number.isSafeInteger(link.userId)
      && typeof link.name === 'string'
      && typeof link.url === 'string'
      && isHttpUrl(link.url)
      && typeof link.isVisible === 'boolean'
      && Number.isFinite(link.position)
  );
}

function isUserEducation(educations) {
  return Array.isArray(educations) && educations.every(education =>
    education !== null
      && typeof education === 'object'
      && Number.isSafeInteger(education.educationId)
      && Number.isSafeInteger(education.resumeId)
      && typeof education.institutionName === 'string'
      && typeof education.fieldOfStudy === 'string'
      && typeof education.degree === 'string'
      && Number.isSafeInteger(education.startYear)
      && (education.endYear === null || Number.isSafeInteger(education.endYear))
      && Number.isSafeInteger(education.position)
  );
}

function isSkillCategories(categories, resumeId) {
  return Array.isArray(categories) && categories.every(category =>
    category !== null
      && typeof category === 'object'
      && Number.isSafeInteger(category.skillCategoryId)
      && category.resumeId === resumeId
      && typeof category.name === 'string'
      && Number.isSafeInteger(category.position)
  );
}

function isUserResumes(resumes) {
  return Array.isArray(resumes) && resumes.every(resume =>
    resume !== null
      && typeof resume === 'object'
      && Number.isSafeInteger(resume.resumeId)
      && Number.isSafeInteger(resume.userId)
      && typeof resume.name === 'string'
      && typeof resume.jobTitle === 'string'
      && typeof resume.summary === 'string'
      && typeof resume.isSelected === 'boolean'
      && Number.isSafeInteger(resume.position)
  );
}

function isValidDate(value) {
  return typeof value === 'string' && Number.isFinite(Date.parse(value));
}

function isUserExperiences(experiences) {
  return Array.isArray(experiences) && experiences.every(experience =>
    experience !== null
      && typeof experience === 'object'
      && Number.isSafeInteger(experience.experienceId)
      && Number.isSafeInteger(experience.resumeId)
      && typeof experience.companyName === 'string'
      && typeof experience.jobTitle === 'string'
      && isValidDate(experience.startDate)
      && (experience.endDate === null || isValidDate(experience.endDate))
      && Number.isSafeInteger(experience.position)
  );
}

function isExperienceDescriptions(descriptions, experienceId) {
  return Array.isArray(descriptions) && descriptions.every(description =>
    description !== null
      && typeof description === 'object'
      && Number.isSafeInteger(description.experienceDescriptionId)
      && description.experienceId === experienceId
      && typeof description.description === 'string'
      && Number.isSafeInteger(description.position)
  );
}

function sortByPositionThenDate(items, getDate, currentDate) {
  return items
    .slice()
    .sort((a, b) => a.position - b.position)
    .sort((a, b) => (getDate(b) ?? currentDate) - (getDate(a) ?? currentDate));
}

function detectLanguage(text, fallback = 'pl') {
  const polishWords = new Set([
    'aplikacji', 'doświadczenie', 'doświadczeniem', 'jakości', 'które', 'który',
    'oprogramowania', 'oraz', 'podczas', 'polska', 'polski', 'pracy', 'projektowałem', 'rozwijałem',
    'tworzyłem', 'utrzymania', 'wymagania', 'wykorzystaniem', 'wdrażania',
    'wdrożenia', 'zespole'
  ]);
  const englishWords = new Set([
    'and', 'applications', 'backend', 'building', 'business', 'clean', 'code',
    'development', 'designing', 'education', 'experience', 'experienced', 'poland',
    'for', 'from', 'in', 'maintainability', 'of', 'requirements', 'services',
    'software', 'systems', 'the', 'to', 'using', 'web', 'with'
  ]);
  const words = text.toLocaleLowerCase().match(/[a-ząćęłńóśźż]+/g) || [];
  let polishScore = (text.match(/[ąćęłńóśźż]/gi) || []).length * 2;
  let englishScore = 0;

  for (const word of words) {
    if (polishWords.has(word)) polishScore++;
    if (englishWords.has(word)) englishScore++;
  }

  return polishScore === englishScore
    ? fallback
    : polishScore > englishScore ? 'pl' : 'en';
}

function updateSectionHeadings(profile, resume, links, educations, experiences, skillCategories) {
  const defaultLanguage = detectLanguage(resume.summary);
  const contentBySection = {
    about: resume.summary,
    experience: experiences.flatMap(experience => [
      experience.companyName,
      experience.jobTitle,
      ...experience.descriptions.map(item => item.description)
    ]).join(' '),
    skills: skillCategories.map(category => category.name).join(' '),
    education: educations.map(education =>
      `${education.institutionName} ${education.fieldOfStudy} ${education.degree}`
    ).join(' '),
    social: links.map(link => link.name).join(' ')
  };
  const headingText = {
    about: { pl: 'O mnie', en: 'About me' },
    experience: { pl: 'Doświadczenie', en: 'Experience' },
    skills: { pl: 'Umiejętności', en: 'Skills' },
    education: { pl: 'Edukacja', en: 'Education' },
    social: { pl: 'Linki', en: 'Links' }
  };

  for (const [sectionId, content] of Object.entries(contentBySection)) {
    const section = document.getElementById(sectionId);
    const language = detectLanguage(content, defaultLanguage);
    section.lang = language;
    section.querySelector('h2').textContent = headingText[sectionId][language];
  }

  const contactLanguage = detectLanguage(
    `${profile.city} ${profile.country}`,
    defaultLanguage
  );
  const contactLabels = {
    pl: { email: 'E-mail', phone: 'Telefon', location: 'Adres' },
    en: { email: 'Email', phone: 'Phone', location: 'Location' }
  };
  document.querySelector('.contact').lang = contactLanguage;
  document.getElementById('email-label').textContent = contactLabels[contactLanguage].email;
  document.getElementById('phone-label').textContent = contactLabels[contactLanguage].phone;
  document.getElementById('location-label').textContent = contactLabels[contactLanguage].location;
}

function setUserStatus(message, isError) {
  userStatus.textContent = message;
  userStatus.classList.toggle('is-error', isError);
}

function renderUserProfile(profile) {
  document.getElementById('first-name').textContent = profile.firstName;
  document.getElementById('last-name').textContent = profile.lastName;

  const email = document.getElementById('email');
  email.textContent = profile.email;
  email.href = `mailto:${profile.email}`;

  const phone = document.getElementById('phone');
  phone.textContent = profile.phoneNumber;
  phone.href = `tel:${profile.phoneNumber.replace(/[^\d+]/g, '')}`;

  document.getElementById('location').textContent = [profile.city, profile.country]
    .filter(Boolean)
    .join(', ');
}

function renderUserResume(resume) {
  document.getElementById('job-title').textContent = resume.jobTitle;
  document.getElementById('resume-summary').textContent = resume.summary;
}

function renderSkillCategories(categories) {
  const skillsList = document.getElementById('skills-list');
  const orderedCategories = categories
    .slice()
    .sort((a, b) => a.position - b.position);

  skillsList.replaceChildren();
  if (orderedCategories.length === 0) {
    const emptyMessage = document.createElement('p');
    emptyMessage.className = 'skills-empty';
    emptyMessage.textContent = 'Brak kategorii umiejętności.';
    skillsList.append(emptyMessage);
    return;
  }

  for (const category of orderedCategories) {
    const group = document.createElement('div');
    group.className = 'skill-group';

    const name = document.createElement('h3');
    name.textContent = category.name;
    group.append(name);
    skillsList.append(group);
  }
}

function showResumeUnavailable() {
  document.getElementById('job-title').textContent = 'Brak wybranego CV';
  document.getElementById('resume-summary').textContent = 'Brak wybranego CV dla tego użytkownika.';

  const educationList = document.getElementById('education-list');
  const educationMessage = document.createElement('p');
  educationMessage.className = 'education-empty';
  educationMessage.textContent = 'Wybierz CV, aby wyświetlić wykształcenie.';
  educationList.replaceChildren(educationMessage);

  const experienceList = document.getElementById('experience-list');
  const experienceMessage = document.createElement('p');
  experienceMessage.className = 'experience-empty';
  experienceMessage.textContent = 'Wybierz CV, aby wyświetlić doświadczenie.';
  experienceList.replaceChildren(experienceMessage);

  renderSkillCategories([]);
}

function renderUserLinks(links) {
  const linksList = document.getElementById('links-list');
  const visibleLinks = links
    .filter(link => link.isVisible)
    .sort((a, b) => a.position - b.position);

  linksList.replaceChildren();
  if (visibleLinks.length === 0) {
    const emptyMessage = document.createElement('p');
    emptyMessage.className = 'links-empty';
    emptyMessage.textContent = 'Brak widocznych linków.';
    linksList.append(emptyMessage);
    return;
  }

  for (const link of visibleLinks) {
    const container = document.createElement('div');
    container.className = 'social-link';

    const anchor = document.createElement('a');
    anchor.href = link.url;
    const displayUrl = new URL(link.url);
    displayUrl.pathname = displayUrl.pathname.replace(/\/+$/, '');
    const displayHost = displayUrl.host.replace(/^www\./i, '');
    anchor.textContent = `${displayHost}${displayUrl.pathname}${displayUrl.search}${displayUrl.hash}`;
    anchor.setAttribute('aria-label', `${link.name}: ${anchor.textContent}`);
    container.append(anchor);
    linksList.append(container);
  }
}

function renderUserEducation(educations) {
  const educationList = document.getElementById('education-list');
  const orderedEducation = sortByPositionThenDate(
    educations,
    education => education.endYear,
    new Date().getFullYear()
  );

  educationList.replaceChildren();
  if (orderedEducation.length === 0) {
    const emptyMessage = document.createElement('p');
    emptyMessage.className = 'education-empty';
    emptyMessage.textContent = 'Brak danych edukacyjnych.';
    educationList.append(emptyMessage);
    return;
  }

  for (const education of orderedEducation) {
    const entry = document.createElement('div');
    entry.className = 'education-entry';

    const field = document.createElement('h3');
    field.textContent = education.fieldOfStudy;

    const details = document.createElement('p');
    details.append(
      document.createTextNode(education.institutionName),
      document.createElement('br'),
      document.createTextNode(education.degree)
    );

    const date = document.createElement('p');
    date.className = 'side-date';
    date.textContent = `${education.startYear} — ${education.endYear ?? 'OBECNIE'}`;

    entry.append(field, details, date);
    educationList.append(entry);
  }
}

function renderUserExperiences(experiences, fallbackLanguage) {
  const experienceList = document.getElementById('experience-list');
  const orderedExperiences = sortByPositionThenDate(
    experiences,
    experience => experience.endDate === null ? null : Date.parse(experience.endDate),
    Date.now()
  );

  experienceList.replaceChildren();
  if (orderedExperiences.length === 0) {
    const emptyMessage = document.createElement('p');
    emptyMessage.className = 'experience-empty';
    emptyMessage.textContent = 'Brak danych o doświadczeniu.';
    experienceList.append(emptyMessage);
    return;
  }

  for (const experience of orderedExperiences) {
    const entry = document.createElement('article');
    entry.className = 'entry';

    const top = document.createElement('div');
    top.className = 'entry-top';

    const companyDetails = document.createElement('div');
    const jobTitle = document.createElement('h3');
    jobTitle.textContent = experience.jobTitle;
    const company = document.createElement('p');
    company.className = 'company';
    company.textContent = experience.companyName;
    companyDetails.append(jobTitle, company);

    const date = document.createElement('p');
    date.className = 'date';
    const experienceLanguage = detectLanguage(
      experience.descriptions.map(item => item.description).join(' '),
      fallbackLanguage
    );
    const dateFormatter = new Intl.DateTimeFormat(
      experienceLanguage === 'en' ? 'en-US' : 'pl-PL',
      { month: 'long', year: 'numeric' }
    );
    const startDate = dateFormatter.format(new Date(experience.startDate));
    const endDate = experience.endDate === null
      ? experienceLanguage === 'en' ? 'PRESENT' : 'OBECNIE'
      : dateFormatter.format(new Date(experience.endDate));
    date.textContent = `${startDate} — ${endDate}`;
    top.append(companyDetails, date);
    entry.append(top);

    const descriptions = experience.descriptions
      .slice()
      .sort((a, b) => a.position - b.position);
    if (descriptions.length > 0) {
      const list = document.createElement('ul');
      for (const description of descriptions) {
        const item = document.createElement('li');
        item.textContent = description.description;
        list.append(item);
      }
      entry.append(list);
    } else {
      const emptyMessage = document.createElement('p');
      emptyMessage.className = 'experience-empty';
      emptyMessage.textContent = 'Brak opisów dla tego stanowiska.';
      entry.append(emptyMessage);
    }

    experienceList.append(entry);
  }
}

async function loadUserProfile(userIndex) {
  userIndexInput.disabled = true;
  loadButton.disabled = true;
  setUserStatus('Ładowanie danych...', false);

  try {
    const headers = { Accept: 'application/json' };
    const [response, linksResponse, resumesResponse] = await Promise.all([
      fetch(`http://localhost:5145/api/users/${userIndex}`, { headers }),
      fetch(`http://localhost:5145/api/links/parent/${userIndex}`, { headers }),
      fetch(`http://localhost:5145/api/resumes/parent/${userIndex}`, { headers })
    ]);

    if (!response.ok) {
      throw new Error(response.status === 404
        ? `Nie znaleziono użytkownika ${userIndex}.`
        : `API zwróciło błąd HTTP ${response.status}.`);
    }

    if (!resumesResponse.ok) {
      throw new Error(resumesResponse.status === 404
        ? `Nie znaleziono CV użytkownika ${userIndex}.`
        : `API zwróciło błąd HTTP ${resumesResponse.status} podczas pobierania CV.`);
    }

    if (!linksResponse.ok) {
      throw new Error(linksResponse.status === 404
        ? `Nie znaleziono linków użytkownika ${userIndex}.`
        : `API zwróciło błąd HTTP ${linksResponse.status} podczas pobierania linków.`);
    }

    const profile = await response.json();
    if (!isUserProfile(profile)) {
      throw new Error('API zwróciło nieprawidłowe dane użytkownika.');
    }

    const links = await linksResponse.json();
    if (!isUserLinks(links)) {
      throw new Error('API zwróciło nieprawidłowe dane linków.');
    }

    const resumes = await resumesResponse.json();
    if (!isUserResumes(resumes)) {
      throw new Error('API zwróciło nieprawidłowe dane CV.');
    }

    const selectedResume = resumes.find(resume => resume.isSelected);
    if (!selectedResume) {
      renderUserProfile(profile);
      renderUserLinks(links);
      showResumeUnavailable();
      setUserStatus(`Użytkownik ${userIndex} nie ma wybranego CV.`, true);
      return;
    }

    const [educationResponse, experienceResponse, skillCategoriesResponse] = await Promise.all([
      fetch(`http://localhost:5145/api/educations/parent/${selectedResume.resumeId}`, { headers }),
      fetch(`http://localhost:5145/api/experiences/parent/${selectedResume.resumeId}`, { headers }),
      fetch(`http://localhost:5145/api/skillcategories/parent/${selectedResume.resumeId}`, { headers })
    ]);
    if (!educationResponse.ok) {
      throw new Error(educationResponse.status === 404
        ? `Nie znaleziono danych edukacyjnych dla wybranego CV.`
        : `API zwróciło błąd HTTP ${educationResponse.status} podczas pobierania edukacji.`);
    }

    if (!experienceResponse.ok) {
      throw new Error(experienceResponse.status === 404
        ? `Nie znaleziono doświadczenia dla wybranego CV.`
        : `API zwróciło błąd HTTP ${experienceResponse.status} podczas pobierania doświadczenia.`);
    }

    if (!skillCategoriesResponse.ok) {
      throw new Error(skillCategoriesResponse.status === 404
        ? 'Nie znaleziono kategorii umiejętności dla wybranego CV.'
        : `API zwróciło błąd HTTP ${skillCategoriesResponse.status} podczas pobierania kategorii umiejętności.`);
    }

    const educations = await educationResponse.json();
    if (!isUserEducation(educations)) {
      throw new Error('API zwróciło nieprawidłowe dane edukacyjne.');
    }

    const experiences = await experienceResponse.json();
    if (!isUserExperiences(experiences)) {
      throw new Error('API zwróciło nieprawidłowe dane o doświadczeniu.');
    }

    const skillCategories = await skillCategoriesResponse.json();
    if (!isSkillCategories(skillCategories, selectedResume.resumeId)) {
      throw new Error('API zwróciło nieprawidłowe dane kategorii umiejętności.');
    }

    const experiencesWithDescriptions = await Promise.all(experiences.map(async experience => {
      const descriptionsResponse = await fetch(
        `http://localhost:5145/api/experiencedescriptions/parent/${experience.experienceId}`,
        { headers }
      );
      if (!descriptionsResponse.ok) {
        throw new Error(descriptionsResponse.status === 404
          ? `Nie znaleziono opisów doświadczenia ${experience.experienceId}.`
          : `API zwróciło błąd HTTP ${descriptionsResponse.status} podczas pobierania opisów doświadczenia.`);
      }

      const descriptions = await descriptionsResponse.json();
      if (!isExperienceDescriptions(descriptions, experience.experienceId)) {
        throw new Error(`API zwróciło nieprawidłowe opisy doświadczenia ${experience.experienceId}.`);
      }

      return { ...experience, descriptions };
    }));

    renderUserProfile(profile);
    renderUserResume(selectedResume);
    renderUserLinks(links);
    renderUserEducation(educations);
    renderSkillCategories(skillCategories);
    renderUserExperiences(
      experiencesWithDescriptions,
      detectLanguage(selectedResume.summary)
    );
    updateSectionHeadings(
      profile,
      selectedResume,
      links,
      educations,
      experiencesWithDescriptions,
      skillCategories
    );
    setUserStatus(`Wczytano użytkownika ${profile.userId}.`, false);
  } catch (error) {
    setUserStatus(error instanceof TypeError
      ? 'Nie można połączyć się z API. Sprawdź, czy działa pod adresem http://localhost:5145.'
      : error.message, true);
  } finally {
    userIndexInput.disabled = false;
    loadButton.disabled = false;
  }
}

userForm.addEventListener('submit', event => {
  event.preventDefault();
  const userIndex = Number(userIndexInput.value);
  if (!Number.isSafeInteger(userIndex) || userIndex < 1) {
    setUserStatus('Podaj dodatni numer użytkownika.', true);
    userIndexInput.focus();
    return;
  }

  loadUserProfile(userIndex);
});

loadUserProfile(Number(userIndexInput.value));
