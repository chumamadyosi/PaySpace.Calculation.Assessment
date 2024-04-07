CREATE INDEX IX_TaxRates_Country_RateCode ON TaxRates (fkCountryId, RateCode);

CREATE INDEX IX_TaxCalculations_IsCalculated ON TaxCalculations (IsCalculated);
CREATE INDEX IX_TaxCalculations_PkTaxCalculationId ON TaxCalculations (PkTaxCalculationId);

CREATE INDEX IX_Countries_PkCountryId ON Countries (PkCountryId);

CREATE INDEX IX_TaxBracketLines_LowerLimit ON TaxBracketLines (LowerLimit);
CREATE INDEX IX_TaxBracketLines_UpperLimit ON TaxBracketLines (UpperLimit);

CREATE INDEX IX_TaxRates_FlatRate_MinimumThreshold ON TaxRates (FkCountryId, RateCode);

