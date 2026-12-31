# G12-001 — Existing Edulytics content and identity comparison

**Date:** 2026-12-31  
**Authoritative unified lesson:** G12-U01-L01 — مفهوم الدالة والمجال والمدى  
**Scope:** inspect existing G12 General/Advanced content and the current Rich V2 Arabic pattern without changing production files or routing.

## Existing Grade 12 content packs

| Existing artifact | Language/pathway | Existing first lesson | Comparison to approved unified lesson |
|---|---|---|---|
| uae-g12-general-t1-ogl-v1.lesson-content-pack.json | AcademicLanguage=en; General | Graphing Quadratic Functions | Not equivalent to مفهوم الدالة والمجال والمدى. Do not reuse as G12-001 content. |
| uae-g12-advanced-t1-ogl-v1.lesson-content-pack.json | AcademicLanguage=en; Advanced | Polynomials and Rational Functions | Not equivalent to مفهوم الدالة والمجال والمدى. Do not reuse as G12-001 content. |

Both existing Grade 12 content packs identify UAE-MOE-MATH but contain distinct General and Advanced lesson sequences, English learner text, and non-matching first lesson content. The unified Arabic index requires one lesson list integrating relevant source coverage from both pathways, not a choice between student pathways. The existing lesson identities therefore cannot be relabelled or reused for the unified lesson.

## Existing Rich V2 Arabic pattern

The repository contains the Arabic Grade 10 Rich V2 artifact at:

- src/Edulytics.Core/Curriculum/LessonContent/RichV2/uae-g10-general-u01-l01-ar.rich-lesson-v2.json

It demonstrates a standalone Arabic Rich V2 lesson structure with ExplanationParagraphs, KeyConcepts, WorkedExamples, step-by-step reasoning and additional lesson material. It is a useful structural precedent only; Grade 10 content and its LessonCode must not be copied into Grade 12.

## Safe mapping decision

- Do not mutate either existing Grade 12 General or Advanced pack.
- Do not relabel an English General/Advanced lesson as the unified Arabic lesson.
- Do not create a replacement LessonCode from the index ID; the current runtime LessonCode and routing must be discovered and mapped safely first.
- Do not register, publish or route a new Arabic pack during this A–B–C evidence pass.
- The existing Rich V2 schema is a viable content-format precedent, but the new G12 lesson needs its own validated content artifact and correct runtime identity before integration.

## Runtime and technical limitations

The current branch has no local Git working copy available on the connected machine; the available D:\\subject\\emirates\\Edulytics-UAE-Deploy directory is not a Git repository. This comparison therefore used the main-branch source artifacts via GitHub. No .NET build, route execution, content selection test, migration, production database write or Stage D test was run.

## Status

**IDENTITY_COMPARISON_PARTIAL.** The current first lesson entries in the two existing Grade 12 English packs are demonstrably non-equivalent to the approved unified Arabic lesson. Runtime LessonCode mapping and fallback behaviour remain unverified. Stage A remains open; B/C remain incomplete.