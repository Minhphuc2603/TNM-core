import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [];

@NgModule({
  imports: [RouterModule.forChild([
    {
      path: '',
      children: [
        {
          path: 'lead',
          loadChildren: () => import('./lead/lead.module').then((m) => m.LeadModule),
          data: { permission: 'Pages.Settings.CompanyInformations' },
        },
        {
          path: 'opportunity',
          loadChildren: () => import('./opportunity/opportunity.module').then(m => m.OpportunityModule),
          data: { permission: 'Pages.Settings.CategoryGroups' }
        },
        {
          path: 'bid',
          loadChildren: () => import('./bid/bid.module').then(m => m.BidModule),
          data: { permission: 'Pages.CustomerManagement.Bids' }
        },
        {
          path: 'quote',
          loadChildren: () => import('./quote/quote.module').then((m) => m.QuoteModule),
          data: { permission: 'Pages.Settings.SystemParameters' },
        },
        {
          path: 'customer',
          loadChildren: () => import('./customer/customer.module').then((m) => m.CustomerModule),
          data: { permission: 'Pages.Settings.OrganizationUnits' },
        },
        {
          path: 'customer-care',
          loadChildren: () => import('./customer-care/customer-care.module').then(m => m.CustomerCareModule),
          data: { permission: 'Pages.Settings.NotifiSettings' }
        },
        {
          path: 'promotion',
          loadChildren: () => import('./promotion/promotion.module').then((m) => m.PromotionModule),
          data: { permission: 'Pages.Settings.SystemParameters' },
        },
        {
          path: 'loyal-customer',
          loadChildren: () => import('./loyal-customer/loyal-customer.module').then((m) => m.LoyalCustomerModule),
          data: { permission: 'Pages.Settings.OrganizationUnits' },
        },
        {
          path: 'contact',
          loadChildren: () => import('.//contact/contact.module').then((m) => m.ContactModule),
          data: { permission: 'Pages.Settings.OrganizationUnits' },
        },
      ],
    },
  ])],
  exports: [RouterModule]
})
export class CustomerManagementRoutingModule { }
