// Azure Static Web App for the portfolio site.
// Deploy once per environment:
//   az group create --name rg-portfolio --location westeurope
//   az deployment group create --resource-group rg-portfolio --parameters infra/main.bicepparam
// The site content itself is deployed by .github/workflows/deploy.yml.

targetScope = 'resourceGroup'

@description('Name of the Static Web App.')
param name string = 'stapp-portfolio'

@description('Region for the Static Web App metadata. Content is served from the global edge network.')
@allowed([
  'westeurope'
  'centralus'
  'eastus2'
  'westus2'
  'eastasia'
])
param location string = 'westeurope'

@description('Free is enough for a static site with up to two custom domains.')
@allowed([
  'Free'
  'Standard'
])
param sku string = 'Free'

@description('Allow preview environments for pull requests.')
param enablePullRequestPreviews bool = true

param tags object = {
  project: 'portfolio'
}

resource staticSite 'Microsoft.Web/staticSites@2024-11-01' = {
  name: name
  location: location
  tags: tags
  sku: {
    name: sku
    tier: sku
  }
  properties: {
    // Deployment happens from GitHub Actions with a deployment token,
    // so no repository is linked here.
    allowConfigFileUpdates: true
    stagingEnvironmentPolicy: enablePullRequestPreviews ? 'Enabled' : 'Disabled'
  }
}

@description('Default host name, e.g. for testing before the custom domain is set up.')
output defaultHostname string = staticSite.properties.defaultHostname

output staticSiteName string = staticSite.name
