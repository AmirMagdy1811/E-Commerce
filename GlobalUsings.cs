global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using FluentValidation;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.Extensions.Options;

global using Microsoft.AspNetCore.Authorization;

global using E_Commerce.Entities;
global using E_Commerce.Abstractions;
global using E_Commerce.Contracts.Categories;
global using E_Commerce.Persistence;
global using E_Commerce.Contracts.Products;
global using E_Commerce.Repository.IRepository;
global using E_Commerce.Repository.Repository;
global using E_Commerce.Services;
global using E_Commerce.Contracts.Orders;
global using E_Commerce.Contracts.User;
global using E_Commerce.Abstractions.Consts;
global using E_Commerce.Authentication.Filters;